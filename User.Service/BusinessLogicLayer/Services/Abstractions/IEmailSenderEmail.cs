namespace BusinessLogicLayer.Services.Abstractions;

public interface IEmailSenderService
{
    Task SendEmailAsync(string toEmail, string toName, string subject, string textContent);
}