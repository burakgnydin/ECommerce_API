using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce_API.Entities
{
    public class Basket
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; } 
        public int UserId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        [Column(TypeName =("Decimal(18,4)"))]
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
        [Required]
        public int Quantity { get; set; }
    }
}
