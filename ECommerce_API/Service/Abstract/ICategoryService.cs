using ECommerce_API.Entities;
using ECommerce_API.Entities.DTO;

namespace ECommerce_API.Service.Abstract
{
    public interface ICategoryService
    {
        Task<ServiceResponse<CategoryDto>> AddCategory(CategoryDto categoryDto);
        Task<ServiceResponse<List<Category>>> GetAllCategories();
    }
}
