namespace MyAcademy_AirbnbProject.Services.Abstract
{
     public interface IEmailService
    {
        Task SendEmailAsync(string receiverEmail, string subject, string body);
    }
}
