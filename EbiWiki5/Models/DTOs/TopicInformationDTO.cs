using EbiWiki5.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EbiWiki5.Models.DTOs
{
    public class TopicInformationDTO
    {
        public string topicID { get; set; }
        public string topicName { get; set; }
        public string topicDescription { get; set; }
        public string categoryID { get; set; }
        public string? parentTopicId { get; set; }
        public string createdBy { get; set; }
        public DateTime createdAt { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime lastUpdatedAt { get; set; }
    }
}
