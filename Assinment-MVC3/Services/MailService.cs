using Assinment_MVC3.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Assinment_MVC3.Services
{
    public class MailService : IMailService
    {
        private readonly MailSettings _settings;
        private readonly ILogger<MailService> _logger;

        public MailService(IOptions<MailSettings> settings, ILogger<MailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_settings.Password) || string.IsNullOrWhiteSpace(_settings.Email))
            {
                _logger.LogWarning("MailSettings:Password is empty, so the email was not sent. Put the Gmail app password in user-secrets.");
                return false;
            }

            try
            {
                var mail = new MimeMessage
                {
                    Subject = subject,
                    Body = new TextPart("html") { Text = htmlBody }
                };
                mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));
                mail.To.Add(MailboxAddress.Parse(to));

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls, cancellationToken);
                await smtp.AuthenticateAsync(_settings.Email, _settings.Password, cancellationToken);
                await smtp.SendAsync(mail, cancellationToken);
                await smtp.DisconnectAsync(true, cancellationToken);
                return true;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to send email to {Email}.", to);
                return false;
            }
        }
    }
}
