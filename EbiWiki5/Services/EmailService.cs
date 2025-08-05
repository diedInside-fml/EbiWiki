using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Options;
using EbiWiki5.Models;

namespace EbiWiki5.Services
{
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _smtpSettings;

        public EmailService(IOptions<SmtpSettings> smtpSettings)
        {
            _smtpSettings = smtpSettings.Value;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = false)
        {
            try
            {
                Console.WriteLine($"Attempting to send email to: {toEmail}");
                Console.WriteLine($"SMTP Host: {_smtpSettings.Host}:{_smtpSettings.Port}");
                Console.WriteLine($"SMTP Username: {_smtpSettings.UserName}");
                Console.WriteLine($"From Email: {_smtpSettings.FromEmail}");
                Console.WriteLine($"Is HTML: {isHtml}");
                Console.WriteLine($"Body length: {body.Length} characters");
                Console.WriteLine($"Body preview (first 200 chars): {body.Substring(0, Math.Min(200, body.Length))}");

                using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
                {
                    EnableSsl = _smtpSettings.EnableSsl,
                    Credentials = new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password)
                };

                var message = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.FromEmail, _smtpSettings.FromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };

                message.To.Add(toEmail);

                Console.WriteLine("Sending email...");
                await client.SendMailAsync(message);
                Console.WriteLine("Email sent successfully!");
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception details for debugging
                Console.WriteLine($"Email sending failed: {ex.Message}");
                Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<bool> SendNewsletterAsync(string toEmail, string subject, string body)
        {
            var htmlBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <div style='background-color: #007bff; color: white; padding: 20px; text-align: center;'>
                        <h1 style='margin: 0;'>EBI Software</h1>
                    </div>
                    <div style='padding: 20px; background-color: #f8f9fa;'>
                        {body}
                    </div>
                    <div style='background-color: #6c757d; color: white; padding: 15px; text-align: center; font-size: 12px;'>
                        <p>© 2025 EBI Software. All rights reserved.</p>
                        <p>To unsubscribe, please contact us.</p>
                    </div>
                </div>";

            return await SendEmailAsync(toEmail, subject, htmlBody, true);
        }

        public async Task<bool> SendNewsletterWithImageAsync(string toEmail, string subject, string body, string imagePath = null)
        {
            string imageHtml = "";

            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                try
                {
                    // Get file info for attachment
                    var fileName = Path.GetFileName(imagePath);
                    imageHtml = $"<img src='cid:{fileName}' alt='Newsletter Image' style='max-width: 100%; height: auto; margin: 20px 0;' />";
                    Console.WriteLine($"Image prepared for attachment. File: {fileName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error preparing image: {ex.Message}");
                }
            }

            var htmlBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <div style='background-color: #007bff; color: white; padding: 20px; text-align: center;'>
                        <h1 style='margin: 0;'>EBI Software</h1>
                    </div>
                    <div style='padding: 20px; background-color: #f8f9fa;'>
                        {imageHtml}
                        {body}
                    </div>
                    <div style='background-color: #6c757d; color: white; padding: 15px; text-align: center; font-size: 12px;'>
                        <p>© 2025 EBI Software. All rights reserved.</p>
                        <p>To unsubscribe, please contact us.</p>
                    </div>
                </div>";

            Console.WriteLine($"Sending newsletter with image to: {toEmail}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"HTML Body length: {htmlBody.Length} characters");

            return await SendEmailWithAttachmentAsync(toEmail, subject, htmlBody, imagePath);
        }

        public async Task<bool> SendEmailWithAttachmentAsync(string toEmail, string subject, string body, string attachmentPath = null)
        {
            try
            {
                Console.WriteLine($"Attempting to send email with attachment to: {toEmail}");
                Console.WriteLine($"SMTP Host: {_smtpSettings.Host}:{_smtpSettings.Port}");
                Console.WriteLine($"SMTP Username: {_smtpSettings.UserName}");
                Console.WriteLine($"From Email: {_smtpSettings.FromEmail}");
                Console.WriteLine($"Body length: {body.Length} characters");

                using var client = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
                {
                    EnableSsl = _smtpSettings.EnableSsl,
                    Credentials = new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password)
                };

                var message = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.FromEmail, _smtpSettings.FromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                message.To.Add(toEmail);

                // Add attachment if provided
                if (!string.IsNullOrEmpty(attachmentPath) && File.Exists(attachmentPath))
                {
                    var attachment = new Attachment(attachmentPath);
                    attachment.ContentId = Path.GetFileName(attachmentPath);
                    message.Attachments.Add(attachment);
                    Console.WriteLine($"Added attachment: {Path.GetFileName(attachmentPath)}");
                }

                Console.WriteLine("Sending email with attachment...");
                await client.SendMailAsync(message);
                Console.WriteLine("Email with attachment sent successfully!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email sending failed: {ex.Message}");
                Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public async Task<bool> SendBulkNewsletterAsync(List<string> emailList, string subject, string body)
        {
            var successCount = 0;
            var totalCount = emailList.Count;

            foreach (var email in emailList)
            {
                if (await SendNewsletterAsync(email, subject, body))
                {
                    successCount++;
                }
            }

            return successCount == totalCount;
        }
    }
}