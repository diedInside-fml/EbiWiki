namespace EbiWiki5.Models.DTOs.Pages
{
    public class CreateNewPageDTO
    {
        public string TopicID { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
    }
}
