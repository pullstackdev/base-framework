using ODC.Models;
using System.Text.Json.Serialization;

public class User: BaseEntity
{    
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    [JsonIgnore]
    public string PasswordHash { get; set; }
    public string DeviceId { get; set; }
    public UserRole? Role { get; set; }
    public bool EmailConfirmed { get; set; }
    [JsonIgnore]
    public string? EmailConfirmationToken { get; set; }
    public bool IsAgreedToPrivacyPolicy { get; set; } // KVKK
    public bool IsAgreedToNotDiagnosis { get; set; } // TANI
    public int TotalReportCount { get; set; }
    [JsonIgnore]
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    [JsonIgnore]
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiry { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public DateTime? LastLogoutDate { get; set; }
    public DateTime? LastDeviceChangeDate { get; set; }

    // Navigation properties
    public ICollection<EkgReport> EkgReports { get; set; }
}