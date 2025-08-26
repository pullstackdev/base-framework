using System.ComponentModel.DataAnnotations;

public class ConfirmDeviceChangeRequest
{
    [Required(ErrorMessage = "Id zorunludur")]
    public int UserId { get; set; }
    [Required(ErrorMessage = "Token zorunludur")]
    public string Token { get; set; }

    [Required(ErrorMessage = "Yeni Cihaz Bilgisi zorunludur")]
    public string NewDeviceId { get; set; }
}