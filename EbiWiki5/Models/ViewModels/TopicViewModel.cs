using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.ViewModels
{
    public class TopicViewModel
    {
        public string TopicID { get; set; }

        [Required(ErrorMessage = "Topic name is required")]
        [StringLength(100, ErrorMessage = "Topic name cannot exceed 100 characters")]
        public string TopicName { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters")]
        public string TopicDescription { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string LastUpdatedBy { get; set; }
        public DateTime LastUpdatedAt { get; set; }
    }
}
