using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace ECommerce_API.Entities.Models
{
    public class UserChangePassword
    {
        [Required]
        public string OldPassword { get; set; } = string.Empty;
        [Required]
        public string NewPassword { get; set; } = string.Empty;
        [Compare("NewPassword")]
        [Required]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
