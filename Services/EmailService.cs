using System.Net;
using System.Net.Mail;

namespace InternshipHub.API.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmail(
        string toEmail,
        string subject,
        string body)
    {
        var smtpClient =
            new SmtpClient(
                _configuration["EmailSettings:SmtpServer"])
        {
            Port = int.Parse(
                _configuration["EmailSettings:Port"]!
            ),

            Credentials =
                new NetworkCredential(
                    _configuration["EmailSettings:SenderEmail"],
                    _configuration["EmailSettings:SenderPassword"]
                ),

            EnableSsl = true
        };

        var mailMessage =
            new MailMessage
            {
                From = new MailAddress(
                    _configuration["EmailSettings:SenderEmail"]!
                ),

                Subject = subject,

                Body = body,

                IsBodyHtml = true
            };

        mailMessage.To.Add(toEmail);

        await smtpClient.SendMailAsync(mailMessage);
    }
}