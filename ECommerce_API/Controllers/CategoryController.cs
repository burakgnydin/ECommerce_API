using ECommerce_API.Entities;
using ECommerce_API.Entities.DTO;
using ECommerce_API.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpPut("Add-Category")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ServiceResponse<CategoryDto>>> AddCategory([FromBody] CategoryDto categoryDto)
        {
            if (categoryDto == null || string.IsNullOrEmpty(categoryDto.CategoryName))
            {
                return BadRequest("Category data is invalid.");
            }

            var response = await _categoryService.AddCategory(categoryDto);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }


        [HttpGet("Get-All-Categories")]
        public async Task<ActionResult<ServiceResponse<List<Category>>>> GetAllCategories()
        {
            var response = await _categoryService.GetAllCategories();
            if (!response.Success)
            {
                return NotFound(response.Message);
            }
            return Ok(response);
        }
    }
}
