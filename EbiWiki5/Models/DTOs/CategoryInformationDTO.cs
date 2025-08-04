using EbiWiki5.Models.Entities;

namespace EbiWiki5.Models.DTOs
{
    public class CategoryInformationDTO
    {
        public string categoryID {  get; set; }
        public string categoryName { get; set; }
        public string categoryDescription { get; set; }
        public DateTime createdAt { get; set; }
        public string createdBy { get; set; }
        public DateTime lastUpdatedAt { get; set; }
        public string lastUpdatedBy { get; set; }
        public string systemTypeID { get; set; }
    }
}
