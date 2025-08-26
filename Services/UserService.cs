using AutoMapper;
using Google.Apis.Auth;
using Microsoft.IdentityModel.Tokens;
using ODC.Helpers.Methods;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class UserService : IUserService
{
    private readonly IGenericRepository<User> _userRepository;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IGenericRepository<User> userRepository,
        IConfiguration configuration,
        IEmailService emailService,
        IMapper mapper,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _configuration = configuration;
        _emailService = emailService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
    {
        try
        {
            if (!registerDto.IsAgreedToPrivacyPolicy)
            {
                throw new InvalidOperationException("Kişisel verilerin işlenmesini kabul etmeniz gerekmektedir");
            }            
            // Email benzersizlik kontrolü
            var existingUser = await _userRepository.GetFirstAsync(u => u.Email == registerDto.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Bu email adresi zaten kullanımda");
            }

            // Şifre hashleme
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            var user = new User
            {
                Name = registerDto.Name,
                Surname = registerDto.Surname,
                Email = registerDto.Email,
                PasswordHash = passwordHash,
                DeviceId = registerDto.DeviceId, //TODO: fe şifreli gönder
                                                 //Role = UserRole.User,
                EmailConfirmed = false,
                IsAgreedToPrivacyPolicy = registerDto.IsAgreedToPrivacyPolicy,
                IsAgreedToNotDiagnosis = registerDto.IsAgreedToNotDiagnosis,
                CreatedDate = DateTime.UtcNow,
                TotalReportCount = 10 //TODO: lisansa göre karar verilir, dinamik olmalı ve expireddate eklenebilir
            };
            var createdUser = await _userRepository.AddAsync(user);
            _logger.LogInformation($"Kullanıcı kaydı başarılı: {user.Email}");
            try
            {
                await SendConfirmationEmailAsync(createdUser); //TODO: queue ve retry kurulacak
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Email gönderilemedi: {createdUser.Email}");
            }
            return _mapper.Map<UserDto>(createdUser);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı kaydı sırasında hata oluştu. Email " + registerDto.Email);
            throw;
        }
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        try
        {
            var user = await _userRepository.GetFirstAsync(u => u.Email == loginDto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                throw new InvalidOperationException("Email veya şifre hatalı");
            }
            if (!string.IsNullOrEmpty(user.DeviceId) && user.DeviceId != Platform.Web.ToString().ToLower() && user.DeviceId != loginDto.DeviceId)
            {
                var now = DateTime.UtcNow;
                var lastChange = user.LastDeviceChangeDate;

                if (lastChange.HasValue && lastChange.Value > now.AddDays(-30))
                {
                    throw new InvalidOperationException("Cihaz değişikliğini ayda sadece bir kez yapabilirsiniz");
                }

                //TODO: check
                await SendDeviceChangeConfirmationEmailAsync(user, loginDto.DeviceId);

                throw new UnauthorizedAccessException("Bu hesap başka bir cihazda aktif. Yeni cihaz için e-posta onayı gereklidir. Onayladıktan sonra tekrar deneyebilirsiniz.");
            }

            //TODO: email confirmation will add
            //if (!user.EmailConfirmed)
            //{
            //    throw new InvalidOperationException("Lütfen email adresinizi onaylayın");
            //}

            // JWT token oluşturma
            var accessToken = GenerateJwtToken(user);

            //refresh token
            var refreshToken = TokenHelper.GenerateSecureToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7); // örnek: 7 gün geçerli

            user.LastLoginDate = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
            _logger.LogInformation($"Kullanıcı girişi başarılı: {user.Email}");
            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kullanıcı girişi sırasında hata oluştu. Email: " + loginDto.Email);
            throw;
        }
    }

    public async Task<UserDto> UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException("Kullanıcı Bulunamadı");
        }

        if (!string.IsNullOrEmpty(updateProfileDto.Name))
            user.Name = updateProfileDto.Name;
        if (!string.IsNullOrEmpty(updateProfileDto.Surname))
            user.Surname = updateProfileDto.Surname;

        if (!string.IsNullOrEmpty(updateProfileDto.Email) && user.Email != updateProfileDto.Email)
        {
            // Email değişikliği için yeni onay maili gönder
            user.Email = updateProfileDto.Email;
            user.EmailConfirmed = false;
            try
            {
                await SendConfirmationEmailAsync(user);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, $"Email gönderilemedi: {createdUser.Email}"); //TODO
            }
        }

        await _userRepository.UpdateAsync(user);
        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> GetUserByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user != null ? _mapper.Map<UserDto>(user) : null;
    }
    public async Task<List<User>> GetUsersAsync() //superadmin için User modeli verildi
    {
        return await _userRepository.GetAllAsync();
    }
    public async Task ResendConfirmationEmailAsync(string email)
    {
        var user = await _userRepository.GetFirstAsync(s => s.Email == email);
        if (user == null)
        {
            throw new InvalidOperationException("Bu email adresiyle kayıtlı kullanıcı bulunamadı");
        }
        if (user.EmailConfirmed)
        {
            throw new InvalidOperationException("Bu email adresi zaten onaylanmış");
        }
        try
        {
            await SendConfirmationEmailAsync(user);
        }
        catch (Exception ex)
        {
            //_logger.LogError(ex, $"Email gönderilemedi: {createdUser.Email}"); //TODO
        }
    }
    public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException("Kullanıcı Bulunamadı");
        }

        // Mevcut şifre kontrolü
        if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
        {
            throw new InvalidOperationException("Mevcut şifre hatalı");
        }

        // Yeni şifre hashleme
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _userRepository.UpdateAsync(user);
    }

    public async Task ForgotPasswordAsync(string email)
    {
        var user = await _userRepository.GetFirstAsync(u => u.Email == email);
        if (user == null)
        {
            // Güvenlik için kullanıcı bulunamadı hatası vermeyelim
            //TODO: _logger
            return;
        }

        // Şifre sıfırlama tokeni oluştur
        var token = TokenHelper.GenerateSecureToken();
        user.PasswordResetToken = token;
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);
        await _userRepository.UpdateAsync(user);

        // Şifre sıfırlama maili gönder
        //TODO: config dosyasından al
        var resetLink = $"https://rapidamed.com/change-password?token={token}&email={email}";
        await _emailService.SendPasswordResetEmailAsync(email, resetLink);
    }

    public async Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
    {
        var user = await _userRepository.GetFirstAsync(u =>
            u.Email == resetPasswordDto.Email &&
            u.PasswordResetToken == resetPasswordDto.Token &&
            u.PasswordResetTokenExpiry > DateTime.UtcNow);
        if (user == null)
        {
            throw new InvalidOperationException("Geçersiz veya süresi dolmuş token");
        }

        // Yeni şifre hashleme
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(resetPasswordDto.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        await _userRepository.UpdateAsync(user);
    }

    public async Task<string?> ConfirmEmailAsync(string userId, string token)
    {
        var user = await _userRepository.GetByIdAsync(int.Parse(userId));
        if (user == null || user.EmailConfirmationToken != token)
        {
            return null;
        }

        user.EmailConfirmed = true;
        user.EmailConfirmationToken = null;
        await _userRepository.UpdateAsync(user);
        // Yeni token üret ve dön
        return GenerateJwtToken(user);
    }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        // JWT token validasyonu
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task LogoutAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user != null)
        {
            user.LastLogoutDate = DateTime.UtcNow;
            // Refresh token'ı sıfırla (güvenlik için)
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;

            await _userRepository.UpdateAsync(user);
        }
    }

    private string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(ClaimTypes.IsPersistent, user.EmailConfirmed.ToString()) //Check if email is verified
            }),
            Expires = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["Jwt:DurationInMinutes"])),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"]
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private async Task SendConfirmationEmailAsync(User user)
    {
        // Email onay tokeni oluştur
        var token = TokenHelper.GenerateSecureToken();
        user.EmailConfirmationToken = token;
        await _userRepository.UpdateAsync(user);

        // Onay maili gönder
        var confirmationLink = $"https://rapidamed.com/verify-email?userId={user.Id}&token={token}";
        await _emailService.SendConfirmationEmailAsync(user.Email, confirmationLink);
    }
    private async Task SendDeviceChangeConfirmationEmailAsync(User user, string newDeviceId)
    {
        // Email onay tokeni oluştur
        var token = TokenHelper.GenerateSecureToken();
        user.EmailConfirmationToken = token;
        await _userRepository.UpdateAsync(user);

        // Onay maili gönder
        var link = $"https://rapidamed.com/confirm-device?userId={user.Id}&token={token}&newDeviceId={newDeviceId}";
        await _emailService.SendDeviceChangeConfirmationEmailAsync(user.Email, link);
    }

    public async Task DeleteGDPRAsync(int id)
    {
        //TODO: Silinen veriler ve işlem, sistemde loglanır ve Kullanıcıya e-posta bildirilir.
        await _userRepository.DeleteAsync(id);
    }

    public async Task<UserDto> UpdateReportCountAsync(int userId, int reportCount)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException("Kullanıcı bulunamadı");
        }

        user.TotalReportCount = reportCount;
        user.UpdatedDate = DateTime.UtcNow;

        //TODO: await SendConfirmationEmailAsync(user); //kullanıcıya bildirim gönder

        await _userRepository.UpdateAsync(user);
        return _mapper.Map<UserDto>(user);
    }
    public async Task UpdateAllReportCountAsync(int reportCount)
    {
        var users = await _userRepository.GetAllAsync();
        var updatedUsers = new List<UserDto>();

        foreach (var user in users)
        {
            user.TotalReportCount = reportCount;
            user.UpdatedDate = DateTime.UtcNow;
            //TODO: await SendConfirmationEmailAsync(user);
            await _userRepository.UpdateAsync(user);
        }
    }
    public async Task<AuthResponseDto> RefreshTokenAsync(string token)
    {
        var user = await _userRepository.GetFirstAsync(u => u.RefreshToken == token && u.RefreshTokenExpiry > DateTime.UtcNow);
        if (user == null)
        {
            throw new SecurityTokenException("Geçersiz refresh token");
        }

        var newAccessToken = GenerateJwtToken(user);
        var newRefreshToken = TokenHelper.GenerateSecureToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        await _userRepository.UpdateAsync(user);

        return new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };
    }

    public async Task<AuthResponseDto> LoginWithGoogleAsync(string idToken)
    {
        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new List<string> { _configuration["Google:ClientId"] }
            });

            var email = payload.Email;

            var user = await _userRepository.GetFirstAsync(u => u.Email == email);

            if (user == null)
            {
                user = new User
                {
                    Email = payload.Email,
                    Name = payload.GivenName,
                    Surname = payload.FamilyName,
                    EmailConfirmed = true,
                    CreatedDate = DateTime.UtcNow
                };

                await _userRepository.AddAsync(user);
            }

            // Kullanıcıya token üret
            var accessToken = GenerateJwtToken(user);
            var refreshToken = TokenHelper.GenerateSecureToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            user.LastLoginDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }
        catch (InvalidJwtException ex)
        {
            throw new InvalidOperationException("Geçersiz Google token: " + ex.Message);
        }
    }
    public async Task<bool> ConfirmDeviceChangeAsync(int userId, string token, string newDeviceId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || user.EmailConfirmationToken != token)
            return false;

        user.DeviceId = newDeviceId;
        user.LastDeviceChangeDate = DateTime.UtcNow;
        user.EmailConfirmationToken = null;

        await _userRepository.UpdateAsync(user);
        return true;
    }
}