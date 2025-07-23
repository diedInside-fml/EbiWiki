using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class Subscription
    {
        [Key]
        [Required]
        public int SubscriptionID { get; set; }
        public string Email { get; set; }
        public DateTime SubscribeAt { get; set; }
        public bool IsActive { get; set; }

    }
}
