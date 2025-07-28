using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class Category
    {
        [Key]
        public string categoryID { get; set; }
        public string categoryName {  get; set; }
        public string categoryDescription { get; set; }
        public bool isActive {  get; set; }
        public DateTime createdAt { get; set; }
        public string createdBy { get; set; }
        public Users createdByUser { get; set; }
        public DateTime lastUpdpatedAt { get; set; }
        public string lastUpdatedBy { get; set; }
        public Users lastUpdatedByUser { get; set; }
        public string systemTypeID { get; set; }
        public SystemType UnderSystem { get; set; }
        public List<Topic> Topics { get; set; } = new();

    }
}
