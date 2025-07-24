using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class Pages
    {
        [Key]
        public int PageID { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Version { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public int CreatedByUserID { get; set; }
        public UserAccount CreatedByUser { get; set; }
        public int LastUpdatedByUserID { get; set; }
        public UserAccount UpdatedBy { get; set; }
        public bool IsActive { get; set; }
        public int TopicID { get; set; }
        public Topic Topic { get; set; }

    }
}
