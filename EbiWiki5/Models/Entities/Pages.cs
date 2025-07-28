using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class Pages
    {
        [Key]
        public string pageID { get; set; }
        public string content { get; set; }
        public string version { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime lastUpdatedAt { get; set; }
        public string createdBy { get; set; }
        public Users createdByUser { get; set; }
        public string lastUpdatedBy { get; set; }
        public Users lastUpdatedByUser { get; set; }
        public bool IsActive { get; set; }
        public bool IsHidden { get; set; }
        public string topicID { get; set; }
        public Topic Topic { get; set; }

    }
}
