namespace WEB_3AM_B1_AA01_AutenticacionSegura_OcañaDavid.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string message);
    }
}