using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Net;
using System.Net.Mail;

namespace Services;
public class EmailSender : IEmailSender
{
    private readonly IConfiguration _config;
    public EmailSender(IConfiguration config) { _config = config; }

    public async Task SendEmailAsync(string to, string subject, string html)
    {
        var provider = _config["Email:Provider"] ?? "Smtp";
        if (provider == "SendGrid" && !string.IsNullOrEmpty(_config["Email:SendGridApiKey"]))
        {
            var client = new SendGridClient(_config["Email:SendGridApiKey"]);
            var msg = MailHelper.CreateSingleEmail(
                new EmailAddress(_config["Email:FromEmail"], _config["Email:FromName"]),
                new EmailAddress(to), subject, plainTextContent: null, htmlContent: html);
            await client.SendEmailAsync(msg);
        }
        else
        {
            using var client = new SmtpClient(_config["Email:SmtpHost"], int.Parse(_config["Email:SmtpPort"] ?? "25"));
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(_config["Email:SmtpUser"], _config["Email:SmtpPass"]);
            var mail = new MailMessage(_config["Email:FromEmail"], to, subject, html) { IsBodyHtml = true };
            await client.SendMailAsync(mail);
        }
    }
}
