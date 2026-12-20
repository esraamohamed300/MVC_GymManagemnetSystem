using MVC.MailHelpers;

namespace MVC.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
