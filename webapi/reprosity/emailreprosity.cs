using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Net.Mail;

namespace webapi.reprosity
{
    // IEmailSender.cs
    public interface IEmailSender
    {
        Task SendEmailAsync(string toEmail, string subject, string htmlContent);
    }

    // MailKitEmailSender.cs
    public class MailKitEmailSender : IEmailSender
    {
        private readonly IConfiguration _config;
        public MailKitEmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlContent)
        {
            var smtp = _config.GetSection("Smtp");
            var host = smtp["Host"];
            var port = int.Parse(smtp["Port"]);
            var user = smtp["User"];
            var pass = smtp["Password"];
            var fromName = smtp["FromName"];
            var fromEmail = smtp["FromEmail"];

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = htmlContent };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();

            // ✅ Gmail requires STARTTLS on port 587
            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(user, pass);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

    }
}
