namespace Assinment_MVC3.Services
{
    public interface IMailService
    {
        Task<bool> SendEmailAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default);
    }
}
