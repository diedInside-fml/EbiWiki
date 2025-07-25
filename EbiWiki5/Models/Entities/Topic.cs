using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class Topic
    {
        [Key]
        public int TopicID { get; set; }
        public string TopicName { get; set; }
        public int CategoryID { get; set; }
        public Category Category { get; set; }
        public int? ParentTopicId { get; set; }
        public Topic? ParentTopic { get; set; }
        public List<Topic> ChildTopics { get; set; } = new();
        public int CreatedByUserID { get; set; }
        public UserAccount CreatedByUser { get; set; }
        public int LastUpdatedByUserID { get; set; }
        public UserAccount UpdatedByUser { get; set; }
        public List<Pages> Pages { get; set; } = new();
        public bool isActive { get; set; }
    }
}
