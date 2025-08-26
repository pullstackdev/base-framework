using System.ComponentModel.DataAnnotations;

public class RegisterDto
{
    [Required(ErrorMessage = "Ad zorunludur")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Ad 3-50 karakter arasında olmalıdır")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Soyad zorunludur")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Soyad 3-50 karakter arasında olmalıdır")]
    public string Surname { get; set; }

    [Required(ErrorMessage = "Email zorunludur")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Şifre zorunludur")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Şifre tekrarı zorunludur")]
    [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor")]
    public string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "KVKK onayı zorunludur")]
    public bool IsAgreedToPrivacyPolicy { get; set; }
    [Required(ErrorMessage = "TANI yerine geçmeme onayı zorunludur")]
    public bool IsAgreedToNotDiagnosis { get; set; }
    [Required(ErrorMessage = "Cihaz Bilgisi Zorunludur")]
    public string DeviceId { get; set; }

}

public class LoginDto
{
    [Required(ErrorMessage = "Email zorunludur")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Şifre zorunludur")]
    public string Password { get; set; }
    [Required(ErrorMessage = "Cihaz Bilgisi Zorunludur")]
    public string DeviceId { get; set; }
    public bool RememberMe { get; set; }
}

public class UpdateProfileDto
{
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Ad 3-50 karakter arasında olmalıdır")]
    public string? Name { get; set; }
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Soyad 3-50 karakter arasında olmalıdır")]
    public string? Surname { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string? Email { get; set; }

    public string? CurrentPassword { get; set; }

    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    public string? NewPassword { get; set; }

    [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor")]
    public string? ConfirmNewPassword { get; set; }
}

public class ForgotPasswordDto
{
    [Required(ErrorMessage = "Email zorunludur")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; }
}

public class ResetPasswordDto
{
    [Required]
    public string Token { get; set; }

    [Required(ErrorMessage = "Email zorunludur")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Şifre zorunludur")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    public string NewPassword { get; set; }

    [Required(ErrorMessage = "Şifre tekrarı zorunludur")]
    [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor")]
    public string ConfirmNewPassword { get; set; }
}
public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public int TotalReportCount { get; set; }
}
public class ChangePasswordDto
{
    [Required(ErrorMessage = "Mevcut şifre zorunludur")]
    public string CurrentPassword { get; set; }
    [Required(ErrorMessage = "Yeni şifre zorunludur")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
    public string NewPassword { get; set; }
    [Required(ErrorMessage = "Şifre tekrarı zorunludur")]
    [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor")]
    public string ConfirmNewPassword { get; set; }
}