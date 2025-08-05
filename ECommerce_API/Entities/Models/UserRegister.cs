using System.ComponentModel.DataAnnotations;

namespace ECommerce_API.Entities.Models
{
    public class UserRegister
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, StringLength(25, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;
        [Required]
        [Compare("Password", ErrorMessage = "Your Confirm password does not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
