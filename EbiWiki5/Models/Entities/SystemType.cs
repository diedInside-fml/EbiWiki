using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class SystemType
    {
        [Key]
        public string systemTypeID { get; set; }
        public string systemName { get; set; }
        public DateTime createdAt { get; set; }
        public string createdBy { get; set; }
        public Users createdByUser { get; set; }
        public string lastUpdatedBy { get; set; }
        public Users lastUpdatedByUser { get; set; }
        public List<Category> Categories { get; set; } = new();
        public bool isActive { get; set; }
    }
}
