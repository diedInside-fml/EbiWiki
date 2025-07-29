using EbiWiki5.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Pages
{
    [Key]
    public string pageID { get; set; }
    public string content { get; set; }
    public string version { get; set; }
    public DateTime createdAt { get; set; }
    public DateTime lastUpdatedAt { get; set; }

    public string createdBy { get; set; }
    [ForeignKey("createdBy")]
    public Users createdByUser { get; set; }

    public string lastUpdatedBy { get; set; }
    [ForeignKey("lastUpdatedBy")]
    public Users lastUpdatedByUser { get; set; }

    public bool IsActive { get; set; }
    public bool IsHidden { get; set; }

    public string topicID { get; set; }
    public Topic Topic { get; set; }
}