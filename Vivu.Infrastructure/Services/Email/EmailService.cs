
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Vivu.Application.Interfaces.Email;

namespace Vivu.Infrastructure.Services.Email;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendVerificationEmailAsync(string email, string code)
    {
        var subject = "Verify Your Email - Vivu Travel Platform";
        var body = $@"
            <h2>Email Verification</h2>
            <p>Thank you for registering with Vivu Travel Platform!</p>
            <p>Your verification code is: <strong style='font-size: 24px;'>{code}</strong></p>
            <p>This code will expire in 10 minutes.</p>
            <p>If you didn't request this, please ignore this email.</p>
        ";

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendPasswordResetEmailAsync(string email, string code, string username)
    {
        var subject = "Reset Your Password - Vivu Travel Platform";
        var body = $@"
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
        </head>
        <body style='margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif;'>
            <table width='100%' cellpadding='0' cellspacing='0'>
                <tr>
                    <td align='center' style='padding:20px 0;'>
                        <table width='600' cellpadding='0' cellspacing='0' style='background-color:#ffffff;border-radius:8px;'>
                    
                            <tr>
                                <td style='padding:30px;text-align:center;background-color:#4F46E5;border-radius:8px 8px 0 0;'>
                                    <h1 style='color:#ffffff;margin:0;font-size:24px;'>Vivu Travel</h1>
                                </td>
                            </tr>
                    
                            <tr>
                                <td style='padding:40px 30px;'>
                                    <h2 style='color:#1f2937;margin:0 0 20px;font-size:20px;'>Reset Your Password</h2>
                                    <p style='color:#4b5563;font-size:16px;line-height:1.6;margin:0 0 20px;'>
                                        Hi {username},
                                    </p>
                                    <p style='color:#4b5563;font-size:16px;line-height:1.6;margin:0 0 20px;'>
                                        We received a request to reset your password. Use the code below to reset it:
                                    </p>
                                    <div style='background-color:#f3f4f6;padding:20px;border-radius:8px;text-align:center;margin:20px 0;'>
                                        <p style='color:#6b7280;font-size:14px;margin:0 0 10px;'>Your reset code:</p>
                                        <p style='font-size:36px;font-weight:bold;color:#4F46E5;margin:0;letter-spacing:8px;'>{code}</p>
                                    </div>
                                    <p style='color:#4b5563;font-size:16px;line-height:1.6;margin:20px 0;'>
                                        This code will expire in <strong>10 minutes</strong>.
                                    </p>
                                    <p style='color:#4b5563;font-size:16px;line-height:1.6;margin:20px 0;'>
                                        If you didn't request a password reset, please ignore this email or contact support if you have concerns.
                                    </p>
                                </td>
                            </tr>
                    
                            <tr>
                                <td style='padding:20px 30px;background-color:#fef3c7;border-left:4px solid #f59e0b;'>
                                    <p style='margin:0;font-size:14px;color:#92400e;'>
                                        <strong>🔒 Security Tip:</strong> Never share this code with anyone. Vivu will never ask for your password or reset code.
                                    </p>
                                </td>
                            </tr>
                    
                            <tr>
                                <td style='padding:30px;background-color:#f9fafb;border-radius:0 0 8px 8px;text-align:center;font-size:12px;color:#6b7280;'>
                                    <p style='margin:0 0 10px;'>© 2025 Vivu Travel Platform. All rights reserved.</p>
                                    <p style='margin:0;'>
                                        <a href='mailto:support@vivu.com' style='color:#4F46E5;text-decoration:none;'>Contact Support</a> |
                                        <a href='#' style='color:#6b7280;text-decoration:none;'>Privacy Policy</a>
                                    </p>
                                </td>
                            </tr>
                    
                        </table>
                    </td>
                </tr>
            </table>
        </body>
        </html>";
        await SendEmailAsync(email, subject, body);
    }

    private async Task SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            var smtpHost = _configuration["Email:SmtpHost"];
            var smtpPort = int.Parse(_configuration["Email:SmtpPort"]);
            var smtpUser = _configuration["Email:SmtpUser"];
            var smtpPass = _configuration["Email:SmtpPass"];
            var fromEmail = _configuration["Email:FromEmail"];
            var fromName = _configuration["Email:FromName"];

            using var client = new SmtpClient(smtpHost, smtpPort);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(smtpUser, smtpPass);

            var message = new MailMessage
            {
                From = new MailAddress(fromEmail, fromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            message.To.Add(to);

            await client.SendMailAsync(message);

        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
