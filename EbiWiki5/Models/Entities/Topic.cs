using EbiWiki5.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Topic
{
    [Key]
    public string topicID { get; set; }
    public string topicName { get; set; }
    public string topicDescription { get; set; }

    public string categoryID { get; set; }
    public Category Category { get; set; }

    public string? parentTopicId { get; set; }
    public Topic? parentTopic { get; set; }

    public List<Topic> childTopics { get; set; } = new();

    public string createdBy { get; set; }
    [ForeignKey("createdBy")]
    public Users createdByUser { get; set; }
    public DateTime createdAt { get; set; }
    public string lastUpdatedBy { get; set; }
    [ForeignKey("lastUpdatedBy")]
    public Users updatedByUser { get; set; }
    public DateTime lastUpdatedAt { get; set; }

    public List<Pages> pages { get; set; } = new();
    public bool isActive { get; set; }
}