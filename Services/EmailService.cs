using Microsoft.Extensions.Configuration;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly SmtpClient _smtpClient;
    private readonly string _senderEmail;
    private readonly string _senderName;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;

        var smtpServer = _configuration["EmailSettings:SmtpServer"];
        var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);
        var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
        var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
        _senderEmail = _configuration["EmailSettings:SenderEmail"];
        _senderName = _configuration["EmailSettings:SenderName"];
        var enableSsl = bool.Parse(_configuration["EmailSettings:EnableSsl"]);

        _smtpClient = new SmtpClient(smtpServer, smtpPort)
        {
            Credentials = new NetworkCredential(smtpUsername, smtpPassword),
            EnableSsl = enableSsl
        };
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var mailMessage = new MailMessage
        {
            From = new MailAddress(_senderEmail, _senderName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        mailMessage.To.Add(to);

        await _smtpClient.SendMailAsync(mailMessage);
    }

    public async Task SendConfirmationEmailAsync(string to, string confirmationLink)
    { //TODO: mailing template
        var subject = "Email Onayı";
        var body = $@"
            <h2>Email Adresinizi Onaylayın</h2>
            <p>Email adresinizi onaylamak için aşağıdaki linke tıklayın:</p>
            <p><a href='{confirmationLink}'>Email Adresimi Onayla</a></p>
            <p>Bu linkin geçerlilik süresi 24 saattir.</p>
            <p>Eğer bu işlemi siz yapmadıysanız, lütfen hesabınızın güvenliğini kontrol edin veya bizimle iletişime geçin.</p>";

        await SendEmailAsync(to, subject, body);
    }

    public async Task SendPasswordResetEmailAsync(string to, string resetLink)
    {
        var subject = "Şifre Sıfırlama";
        var body = $@"
            <h2>Şifrenizi Sıfırlayın</h2>
            <p>Şifrenizi sıfırlamak için aşağıdaki linke tıklayın:</p>
            <p><a href='{resetLink}'>Şifremi Sıfırla</a></p>
            <p>Bu linkin geçerlilik süresi 1 saattir.</p>
            <p>Eğer bu işlemi siz yapmadıysanız, lütfen hesabınızın güvenliğini kontrol edin veya bizimle iletişime geçin.</p>";

        await SendEmailAsync(to, subject, body);
    }

    public async Task SendDeviceChangeConfirmationEmailAsync(string to, string link)
    {
        var subject = "Yeni Cihaz Tanımlama";
        var body = $@"
            <h2>Yeni Bir Cihaz Tanımlandı</h2>
            <p>Hesabınıza yeni bir cihazdan giriş yapılmaya çalışıldı.</p>
            <p>Bu işlemi siz yaptıysanız, aşağıdaki bağlantıya tıklayarak onaylayabilirsiniz:</p>
            <p><a href='{link}'>Cihazı Onayla</a></p>
            <p>Bu linkin geçerlilik süresi 1 saattir.</p>
            <p>Eğer bu işlemi siz yapmadıysanız, lütfen hesabınızın güvenliğini kontrol edin veya bizimle iletişime geçin.</p>";

        await SendEmailAsync(to, subject, body);
    }

    public async Task SendContactEmailAsync(string from, string subject, string body)
    {
        var contactSubject = $"[İletişim Formu] | {subject}";
        var contactBody = $@"
        <p><strong>Gönderen:</strong> {from}</p>
        <p><strong>Mesaj:</strong><br/>{body}</p>";

        await SendEmailAsync(_senderEmail, subject, body);
    }
}