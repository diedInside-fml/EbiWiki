using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.ViewModels
{
    public class SubscriptionViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

    }
}
