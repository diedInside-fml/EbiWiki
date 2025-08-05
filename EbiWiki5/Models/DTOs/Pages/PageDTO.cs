namespace EbiWiki5.Models.DTOs.Pages
{
    public class PageDTO
    {
        public string PageID { get; set; } = string.Empty;
        public string TopicID { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime LastUpdatedAt { get; set; }
        public string LastUpdatedBy { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsHidden { get; set; }
    }
}
