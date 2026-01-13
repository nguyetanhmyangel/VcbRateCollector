using MailKit.Security;
using MimeKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;

namespace VcbRateCollector.Services;

public class EmailAlertService: IAlertService
{
    private readonly IConfiguration _config;

    public EmailAlertService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendAsync(string subject, string message)
    {
        var email = new MimeMessage();
        email.From.Add(
            MailboxAddress.Parse(_config["Email:Smtp:From"])
        );
        email.To.Add(
            MailboxAddress.Parse(_config["Email:Smtp:To"])
        );
        email.Subject = subject;

        email.Body = new TextPart("plain")
        {
            Text = message
        };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(
            _config["Email:Smtp:Host"],
            int.Parse(_config["Email:Smtp:Port"]),
            SecureSocketOptions.StartTls
        );

        await smtp.AuthenticateAsync(
            _config["Email:Smtp:Username"],
            _config["Email:Smtp:Password"]
        );

        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }
}
