using MVC.Services.Interfaces;
using MVC.MailHelpers;
using MimeKit;
using MailKit;
using Microsoft.Extensions.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
namespace MVC.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        private readonly MailSettings _mailSettings;

        public MailService(IOptions<MailSettings> options)
        {
            _mailSettings = options.Value;
        }

        public async Task SendEmail(Email email)
        {
            var mail = new MimeMessage() {Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text= email.Body };

            var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
            await smtp.SendAsync(mail);     
            await smtp.DisconnectAsync(true);   

        }
    }
}
