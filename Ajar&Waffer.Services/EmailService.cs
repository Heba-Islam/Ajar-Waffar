using Ajar_Waffer.ServicesAbstraction;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        public EmailService(IConfiguration configuration) => _configuration = configuration;

        public async Task SendOtpEmailAsync(string toEmail, string otpCode)
        {
            var subject = "Your Password Reset OTP - Agar W Wafar";
            var body = BuildOtpEmailBody(otpCode);
            await SendEmailAsync(toEmail, subject, body);
        }

        private static string BuildOtpEmailBody(string otpCode) => string.Format(@"
                    <html><body style='font-family: Arial, sans-serif; padding: 20px;'>
                    <h2 style='color:#2c3e50;'>Password Reset Request</h2>
                    <p>You requested to reset your password for your Ajar&Waffer account.</p>
                    <div style='background:#f8f9fa;padding:15px;border-radius:5px;text-align:center;margin:20px 0;'>
                    <h1 style='color:#e74c3c;letter-spacing:10px;font-size:40px;'>{0}</h1></div>
                    <p><strong>This OTP expires in 5 minutes.</strong></p>
                    <p>If you did not request a reset, ignore this email.</p>
                    <p>Best regards,<br/>The Ajar&Waffer Team</p>
                    </body></html>", otpCode);

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var s = _configuration.GetSection("SmtpSettings");
            using var client = new SmtpClient(s["Host"])
            {
                Port = int.Parse(s["Port"] ?? "587"),
                Credentials = new NetworkCredential(s["Username"], s["Password"]),
                EnableSsl = bool.Parse(s["EnableSsl"] ?? "true")
            };
            var mail = new MailMessage
            {
                From = new MailAddress(s["FromEmail"]!, s["FromName"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mail.To.Add(toEmail);
            await client.SendMailAsync(mail);
        }

        public async Task SendVerificationEmailAsync(string email, string verificationLink)
        {
            var subject = "Verify your email";

             var body = $@"
                        <!DOCTYPE html>
                        <html>
                        <head>
                        <meta charset='UTF-8'>
                        <meta name='viewport' content='width=device-width,initial-scale=1.0'>
                        </head>
                        <body style='margin:0;padding:0;background:#f0f4f8;font-family:Segoe UI,Arial,sans-serif;'>

                        <table width='100%' cellpadding='0' cellspacing='0' style='padding:40px 16px;background:#f0f4f8;'>
                        <tr>
                        <td align='center'>

                          <!-- Card -->
                          <table width='100%' cellpadding='0' cellspacing='0'
                            style='max-width:480px;background:#ffffff;border-radius:16px;
                                   box-shadow:0 20px 50px rgba(0,0,0,0.12);overflow:hidden;'>

                            <!-- Header -->
                            <tr>
                              <td align='center'
                                style='background:linear-gradient(135deg,#0f2a44,#1f4d7a);padding:32px 40px 28px;'>
                                  <h1 style='margin:0;color:#f1c40f;font-size:22px;font-weight:700;letter-spacing:0.5px;'>
                                  Welcome to Ajar Wafer
                                </h1>
                              </td>
                            </tr>

                            <!-- Body -->
                            <tr>
                              <td align='center' style='padding:36px 32px 10px;'>
                                <p style='margin:0;font-size:15px;color:#4b5563;line-height:1.7;'>
                                  Thanks for signing up!<br>
                                  Please confirm your email address to activate your account.
                                </p>
                              </td>
                            </tr>

                            <!-- Button -->
                            <tr>
                              <td align='center' style='padding:28px 32px;'>
                                <a href='{verificationLink}'
                                  style='background:#f1c40f;color:#0f2a44;padding:14px 36px;
                                         text-decoration:none;border-radius:8px;font-size:15px;
                                         font-weight:700;display:inline-block;letter-spacing:0.3px;'>
                                  ✔ Verify Email
                                </a>
                              </td>
                            </tr>

                            <!-- Notes -->
                            <tr>
                              <td align='center' style='padding:0 32px 28px;'>
                                <p style='font-size:13px;color:#9ca3af;margin:0;line-height:1.6;'>
                                  This link will expire in <strong style='color:#6b7280;'>24 hours</strong>.
                                </p>
                                <p style='font-size:13px;color:#9ca3af;margin-top:8px;line-height:1.6;'>
                                  If you didn't create this account, you can safely ignore this email.
                                </p>
                              </td>
                            </tr>

                            <!-- Footer -->
                            <tr>
                              <td align='center'
                                style='padding:20px 32px;border-top:1px solid #f3f4f6;background:#fafafa;border-radius:0 0 16px 16px;'>
                                <p style='font-size:12px;color:#aaa;margin:0;'>
                                  © 2026 Ajar Wafer — All rights reserved
                                </p>
                              </td>
                            </tr>

                          </table>
                          <!-- End Card -->

                        </td>
                        </tr>
                        </table>

                        </body>
                        </html>
                        ";

            await SendEmailAsync(email, subject, body);
        }
    }
}
