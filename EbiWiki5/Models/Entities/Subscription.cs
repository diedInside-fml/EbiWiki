using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.Entities
{
    public class Subscription
    {
        [Key]
        public string subscriptionID { get; set; }
        public string email { get; set; }
        public DateTime subscribeAt { get; set; }
        public bool IsActive { get; set; }

    }
}
