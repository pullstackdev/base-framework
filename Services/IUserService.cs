public interface IUserService
{
    Task<UserDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<UserDto> GetUserByIdAsync(int id);
    Task<List<User>> GetUsersAsync();
    Task<UserDto> UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto);
    Task ResendConfirmationEmailAsync(string email);
    Task ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task ForgotPasswordAsync(string email);
    Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    Task<string?> ConfirmEmailAsync(string userId, string token);
    Task<bool> ValidateTokenAsync(string token);
    Task LogoutAsync(int userId);
    Task DeleteGDPRAsync(int id);
    Task<UserDto> UpdateReportCountAsync(int userId, int reportCount);
    Task UpdateAllReportCountAsync(int reportCount);
    Task<AuthResponseDto> RefreshTokenAsync(string token);
    Task<AuthResponseDto> LoginWithGoogleAsync(string idToken);
    Task<bool> ConfirmDeviceChangeAsync(int userId, string token, string newDeviceId);
}