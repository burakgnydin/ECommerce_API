using ECommerce_API.Entities;

namespace ECommerce_API.Entities.Models
{
    public class ProductSearchResult
    {
        public List<Product> Products { get; set; } = new List<Product>();  
        public int Pages { get; set; }
        public int currentPage { get; set; }    
    }
}
