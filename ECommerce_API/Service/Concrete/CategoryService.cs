using AutoMapper;
using ECommerce_API.DataContext;
using ECommerce_API.Entities;
using ECommerce_API.Entities.DTO;
using ECommerce_API.Service.Abstract;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_API.Service.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public CategoryService(IMapper mapper, ApplicationDbContext context)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ServiceResponse<CategoryDto>> AddCategory(CategoryDto categoryDto)
        {
            var result = await _context.Categories.FirstOrDefaultAsync(x => x.CategoryName.ToLower().Equals(categoryDto.CategoryName.ToLower()));

            if (result!=null)
            {
                return new ServiceResponse<CategoryDto>
                {
                    Success = false,
                    Message = "Category already exists"
                };
            }
            else
            {
                var obj = _mapper.Map<CategoryDto, Category>(categoryDto);
                var addedObj = _context.Categories.Add(obj);
                await _context.SaveChangesAsync();
                return new ServiceResponse<CategoryDto>
                {
                    Data = _mapper.Map<Category, CategoryDto>(addedObj.Entity),
                    Success = true,
                    Message = "Category added successfully"
                };
            }
            
        }

        public async Task<ServiceResponse<List<Category>>> GetAllCategories()
        {
            var result = await _context.Categories.ToListAsync();
            if (result == null)
            {
                return new ServiceResponse<List<Category>>
                {
                    Message = "Does not any categories",
                    Success = false
                };
            }

            return new ServiceResponse<List<Category>>
            {
                Success = true,
                Data = result,
                Message = "Categories retrieved successfully"
            };
        }
    }
}
