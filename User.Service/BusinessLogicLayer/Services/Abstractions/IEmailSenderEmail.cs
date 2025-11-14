namespace User.Service.BusinessLogicLayer.Services;

public interface IEmailSenderService
{
    Task SendEmailAsync(string toEmail, string toName, string subject, string textContent);
}