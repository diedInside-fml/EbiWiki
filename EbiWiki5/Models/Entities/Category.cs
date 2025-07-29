using EbiWiki5.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Category
{
    [Key]
    public string categoryID { get; set; }
    public string categoryName { get; set; }
    public string categoryDescription { get; set; }
    public bool isActive { get; set; }
    public DateTime createdAt { get; set; }

    public string createdBy { get; set; }
    [ForeignKey("createdBy")]
    public Users createdByUser { get; set; }

    public DateTime lastUpdpatedAt { get; set; }

    public string lastUpdatedBy { get; set; }
    [ForeignKey("lastUpdatedBy")]
    public Users lastUpdatedByUser { get; set; }

    public string systemTypeID { get; set; }
    public SystemType UnderSystem { get; set; }

    public List<Topic> Topics { get; set; } = new();
}