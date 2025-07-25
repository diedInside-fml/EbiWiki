using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class Systems
    {
        [Key]
        public int SystemID { get; set; }
        public string SystemName { get; set; }
        public List<Category> Categories { get; set; } = new();
        public bool isActive { get; set; }
    }
}
