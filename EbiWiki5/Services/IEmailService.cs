namespace EbiWiki5.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = false);
        Task<bool> SendNewsletterAsync(string toEmail, string subject, string body);
        Task<bool> SendNewsletterWithImageAsync(string toEmail, string subject, string body, string imagePath = null);
        Task<bool> SendEmailWithAttachmentAsync(string toEmail, string subject, string body, string attachmentPath = null);
        Task<bool> SendBulkNewsletterAsync(List<string> emailList, string subject, string body);
    }
}