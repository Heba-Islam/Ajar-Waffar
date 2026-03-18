using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IEmailService
    {
        Task SendOtpEmailAsync(string toEmail, string otpCode);
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendVerificationEmailAsync(string email, string verificationLink);
    }
}
