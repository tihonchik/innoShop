using MailKit.Net.Smtp;
using MimeKit;

namespace User.Service.BusinessLogicLayer.Services;

public class EmailSenderEmail : IEmailSenderService
{
    public const string senderEmail = "tihonchik1@gmail.com";
    public const string senderName = "tihonchik1@gmail.com";
    public const string smtpServer = "smtp.gmail.com";
    public const int smtpPort = 465;
    public const string smtpUserName = "tihonchik1@gmail.com";
    public const string smtpPassword = "joop etpi nhuh cyph";


    public async Task SendEmailAsync(string toEmail, string toName, string subject, string textContent)
    {
        MimeMessage message = new();
        message.From.Add(new MailboxAddress(senderEmail, senderEmail));
        message.To.Add(new MailboxAddress(toEmail, toName));
        message.Subject = subject;
        message.Body = new TextPart("plain")
        {
            Text = textContent
        };

        using SmtpClient client = new SmtpClient();
        await client.ConnectAsync(smtpServer, smtpPort, true);

        client.Authenticate(smtpUserName, smtpPassword);

        try
        {
            string Result = client.Send(message);
        }
        catch
        {
            //TODO ---
        }

    }
}