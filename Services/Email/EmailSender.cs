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
        var message = new MimeMessage();
        
        message.From.Add(new MailboxAddress(settings["SenderName"], settings["SenderEmail"]));
        message.To.Add(new MailboxAddress("", email));
        message.Subject = subject;

        var bodyBuilder = new BodyBuilder { HtmlBody = htmlMessage };
        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        // Kết nối đến server Gmail
        await client.ConnectAsync(settings["SmtpServer"], int.Parse(settings["SmtpPort"]), MailKit.Security.SecureSocketOptions.StartTls);
        // Đăng nhập bằng App Password
        await client.AuthenticateAsync(settings["SenderEmail"], settings["AppPassword"]);
        // Gửi thư
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
