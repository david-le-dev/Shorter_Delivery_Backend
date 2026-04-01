using Microsoft.Extensions.Options;
using ShorterDelivery.Api.Settings;
using System.Net;
using System.Net.Mail;

namespace ShorterDelivery.Api.Services;

public class SmtpEmailService : IEmailService
{
    private readonly SmtpSettings _smtp;

    public SmtpEmailService(IOptions<SmtpSettings> smtpOptions)
    {
        _smtp = smtpOptions.Value;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlBody)
    {
        var username = _smtp.Username.Trim();
        var password = NormalizePassword(_smtp.Password);

        using var client = new SmtpClient(_smtp.Host, _smtp.Port)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(username, password)
        };

        using var msg = new MailMessage(
            from: new MailAddress(_smtp.FromEmail, _smtp.FromName),
            to: new MailAddress(toEmail)
        )
        {
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        await client.SendMailAsync(msg);
    }

    private static string NormalizePassword(string password)
    {
        // Gmail app passwords are often copied in groups with spaces; SMTP expects the raw token.
        return password.Replace(" ", string.Empty).Trim();
    }
}
