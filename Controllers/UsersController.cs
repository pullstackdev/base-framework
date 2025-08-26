using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ODC.Helpers.Extensions;

namespace Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;

        public UsersController(IUserService userService, IEmailService emailService)
        {
            _userService = userService;
            _emailService = emailService;   
        }

        /// <summary>
        /// Yeni bir kullanıcı kaydeder.
        /// </summary>
        /// <param name="registerDto"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            try
            {
                var user = await _userService.RegisterAsync(registerDto);
                return Ok(user);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Kullanıcı sisteme giriş yapar.
        /// </summary>
        /// <param name="loginDto"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<string>> Login(LoginDto loginDto)
        {
            try
            {
                var token = await _userService.LoginAsync(loginDto);
                return Ok(new { token });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Kullanıcı sistemden çıkış yapar.
        /// </summary>
        /// <returns></returns>
        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            try
            {
                int userId = User.GetUserId();
                await _userService.LogoutAsync(userId);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Kullanıcı profili bilgilerini günceller.
        /// </summary>
        /// <param name="updateProfileDto"></param>
        /// <returns></returns>
        [HttpPut("profile")]
        public async Task<ActionResult<UserDto>> UpdateProfile(UpdateProfileDto updateProfileDto)
        {
            try
            {
                int userId = User.GetUserId();
                var user = await _userService.UpdateProfileAsync(userId, updateProfileDto);
                return Ok(user);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Kullanıcı ID'sine göre kullanıcı bilgilerini getirir.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("id")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                return Ok(user);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Onay mailini tekrar gönderir.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("resend-confirmation-email")]
        public async Task<IActionResult> ResendConfirmationEmailAsync([FromBody] ForgotPasswordDto dto)
        {
            try
            {
                await _userService.ResendConfirmationEmailAsync(dto.Email);
                return Ok(new { message = "Onay maili tekrar gönderildi" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Kullanıcı şifresini unuttuğunda şifre sıfırlama talebi oluşturur.
        /// </summary>
        /// <param name="forgotPasswordDto"></param>
        /// <returns></returns>
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto forgotPasswordDto)
        {
            try
            {
                await _userService.ForgotPasswordAsync(forgotPasswordDto.Email);
                return Ok(new { message = "Şifre sıfırlama talimatları email adresinize gönderildi" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Kullanıcının şifresini sıfırlar.
        /// </summary>
        /// <param name="resetPasswordDto"></param>
        /// <returns></returns>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            try
            {
                await _userService.ResetPasswordAsync(resetPasswordDto);
                return Ok(new { message = "Şifreniz başarıyla değiştirildi" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Kullanıcının şifresini değiştirir.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = User.GetUserId();
            await _userService.ChangePasswordAsync(userId, dto.CurrentPassword, dto.NewPassword);
            return Ok("Şifre başarıyla değiştirildi");
        }
        /// <summary>
        /// Kullanıcının e-posta adresini doğrular.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        [HttpGet("confirm-email")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            var result = await _userService.ConfirmEmailAsync(userId, token);
            if (result is not null)
            {
                return Ok(new { message = "Email adresiniz başarıyla onaylandı" });
            }
            return BadRequest(new { message = "Email onaylama işlemi başarısız" });
        }

        /// <summary>
        /// Kullanıcı iletişim maili gönderir.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("contactemail")]
        [AllowAnonymous]
        public async Task<IActionResult> SendContactEmailAsync(ContactRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _emailService.SendContactEmailAsync(request.From, request.Subject, request.Body);
            return Ok(new { message = "İletiniz başarıyla gönderildi." });
        }

        /// <summary>
        /// Belirtilen ID'ye sahip kulanıcının KVKK kapsamında bilgilerini siler.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGDPR(int id)
        {
            await _userService.DeleteGDPRAsync(id);
            return NoContent();
        }
        /// <summary>
        /// Kullanıcının rapor sayısını günceller.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="reportcount"></param>
        /// <returns></returns>
        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("sla")]
        public async Task<IActionResult> UpdateTotalReportCountAsync([FromQuery] int userId, [FromQuery] int reportcount)
        {
            try
            {
                var user = await _userService.UpdateReportCountAsync(userId, reportcount);
                return Ok(user);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Kullanıcının şifresini değiştirir.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshRequestDto dto)
        {
            var result = await _userService.RefreshTokenAsync(dto.RefreshToken);
            return Ok(result);
        }
        /// <summary>
        /// Google ile giriş yapar.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("login/google")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginWithGoogle([FromBody] GoogleLoginDto dto)
        {
            var result = await _userService.LoginWithGoogleAsync(dto.IdToken);
            return Ok(result);
        }
        /// <summary>
        /// Kullanıcının cihaz değişikliğini onaylar.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("confirm-device")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmDeviceChange([FromBody] ConfirmDeviceChangeRequest request)
        {
            var result = await _userService.ConfirmDeviceChangeAsync(request.UserId, request.Token, request.NewDeviceId);
            if (!result)
                return BadRequest("Cihaz onayı başarısız.");

            return Ok("Cihaz başarıyla güncellendi.");
        }
        //TODO: remove from here and use in superadmin controller
        /// <summary>
        /// Tüm kullanıcıların listesini getirir.
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("usersforsuperadmin")]
        public async Task<IActionResult> GetUsersAsync()
        {
            var result = await _userService.GetUsersAsync();
            return Ok(result);
        }
    }
}