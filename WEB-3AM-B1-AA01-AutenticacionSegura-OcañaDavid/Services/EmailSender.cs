using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace WEB_3AM_B1_AA01_AutenticacionSegura_OcañaDavid.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IEmailService _emailService;

        public EmailSender(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            return _emailService.SendEmailAsync(email, subject, htmlMessage);
        }
    }
}