using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }
        public string CategoryName {  get; set; }
        public string CaregoryDescription { get; set; }
        public bool isActive {  get; set; }
        public DateTime CreateAt { get; set; }
        public int CreatedByUserID { get; set; }
        public UserAccount CreatedByUser { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public int LastUpdatedByUserID { get; set; }
        public UserAccount UpdatedBy { get; set; }
        public int UnderSystemID { get; set; }
        public Systems UnderSystem { get; set; }
        public List<Topic> Topics { get; set; } = new();

    }
}
