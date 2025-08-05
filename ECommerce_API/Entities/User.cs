using System.ComponentModel.DataAnnotations;

namespace ECommerce_API.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public byte[] PasswordSalt { get; set; }
        public byte[] PasswordHash { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public string Role { get; set; } = "Customer";
    }
}
