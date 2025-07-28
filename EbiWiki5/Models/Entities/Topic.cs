using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class Topic
    {
        [Key]
        public string topicID { get; set; }
        public string topicName { get; set; }
        public string categoryID { get; set; }
        public Category Category { get; set; }
        public string? parentTopicId { get; set; }
        public Topic? parentTopic { get; set; }
        public List<Topic> childTopics { get; set; } = new();
        public string createdBy { get; set; }
        public Users createdByUser { get; set; }
        public string lastUpdatedBy { get; set; }
        public Users updatedByUser { get; set; }
        public List<Pages> pages { get; set; } = new();
        public bool isActive { get; set; }
    }
}
