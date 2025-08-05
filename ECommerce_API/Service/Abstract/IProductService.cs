using ECommerce_API.Entities;
using ECommerce_API.Entities.DTO;
using ECommerce_API.Entities.Models;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

namespace ECommerce_API.Service.Abstract
{
    public interface IProductService
    {
        Task<ServiceResponse<ProductDto>> AddProduct(ProductDto productDto);
        Task<ServiceResponse<int>> DeleteProduct(int id);
        Task<ServiceResponse<ProductDto>> UpdateProduct(ProductDto productDto);
        Task<ServiceResponse<IEnumerable<ProductDto>>> GetAllProducts();
        Task<ServiceResponse<ProductDto>> GetProduct(string productName);
        Task<ServiceResponse<List<Product>>> GetProductsByCategory(int categoryId);
        Task<ServiceResponse<List<Product>>> SearchProducts(string searchtext);
        Task<ServiceResponse<ProductSearchResult>> GetProducts(int page);
    }
}
