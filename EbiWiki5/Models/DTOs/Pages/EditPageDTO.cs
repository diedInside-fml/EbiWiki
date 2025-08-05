namespace EbiWiki5.Models.DTOs.Pages
{
    public class EditPageDTO
    {
        public string PageID { get; set; } = string.Empty;
        public string TopicID { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string LastUpdateBy { get; set; } = string.Empty;
        public bool isActive { get; set; }
        public bool isHidden { get; set; }
    }
}
