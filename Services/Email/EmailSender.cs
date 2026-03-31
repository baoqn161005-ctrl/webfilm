using MailKit.Net.Smtp;
using MimeKit;
using webfilm.Services.Interfaces;

namespace webfilm.Services.Email;

public class EmailSender : IEmailSender
{
    private readonly IConfiguration _config;

    public EmailSender(IConfiguration config) => _config = config;

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var settings = _config.GetSection("EmailSettings");
        var senderName = settings["SenderName"] ?? "WebFilm";
        var senderEmail = settings["SenderEmail"] ?? string.Empty;
        var smtpServer = settings["SmtpServer"] ?? string.Empty;
        var smtpPort = int.TryParse(settings["SmtpPort"], out var parsedPort) ? parsedPort : 587;
        var appPassword = settings["AppPassword"] ?? string.Empty;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(senderName, senderEmail));
        message.To.Add(new MailboxAddress(string.Empty, email));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlMessage }.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(smtpServer, smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(senderEmail, appPassword);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
