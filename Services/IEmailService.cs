public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendConfirmationEmailAsync(string to, string confirmationLink);
    Task SendPasswordResetEmailAsync(string to, string resetLink);
    Task SendDeviceChangeConfirmationEmailAsync(string email, string link);
    Task SendContactEmailAsync(string from, string subject, string body);
}