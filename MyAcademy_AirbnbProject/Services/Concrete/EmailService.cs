using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;
using MailKit;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string receiverEmail, string subject, string body)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));

            message.To.Add(MailboxAddress.Parse(receiverEmail));

            message.Subject = subject;

            message.Body = new TextPart("html"){Text = body};

            using var client = new SmtpClient();

            await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.Port, SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.Password);

            await client.SendAsync(message);

            await client.DisconnectAsync(true);
        }
    }
}
