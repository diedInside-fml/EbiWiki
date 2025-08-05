namespace EbiWiki5.Models.DTOs.PageVersions
{
    public class PageVersionDTO
    {
        public string VersionID { get; set; } = string.Empty;
        public string PageID { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string CreatedByFullName { get; set; } = string.Empty;
        public bool IsCurrent { get; set; }
    }
}
