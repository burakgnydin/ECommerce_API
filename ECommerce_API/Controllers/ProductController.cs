using ECommerce_API.Entities;
using ECommerce_API.Entities.DTO;
using ECommerce_API.Entities.Models;
using ECommerce_API.Service.Abstract;
using Google.Apis.Admin.Directory.directory_v1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace ECommerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost("Add-Product")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ServiceResponse<ProductDto>>> CreateProduct(ProductDto productDto)
        {
            var response = await _productService.AddProduct(productDto);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }

        [HttpDelete("Delete-Product/{Id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ServiceResponse<int>>> DeleteProduct(int Id)
        {
            var response = await _productService.DeleteProduct(Id);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }
        [HttpPost("Update-Product")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ServiceResponse<ProductDto>>> UpdateProduct(ProductDto productDto)
        {
            var response = await _productService.UpdateProduct(productDto);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }
        [HttpGet("GetAll-Product")]
        public async Task<ActionResult<ServiceResponse<IEnumerable<ProductDto>>>> GetAllProducts()
        {
            var response = await _productService.GetAllProducts();
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }

        [HttpGet("Get-Product")]
        public async Task<ActionResult<ServiceResponse<ProductDto>>> GetProduct(string productName)
        {
            var response = await _productService.GetProduct(productName);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }

        [HttpGet("Get-ProductsByCategory/{categoryId}")]
        public async Task<ActionResult<ServiceResponse<List<Product>>>> GetProductsByCategory([FromRoute] int categoryId)
        {
            var response = await _productService.GetProductsByCategory(categoryId);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }

        [HttpGet("Pagination")]
        public async Task<ActionResult<ServiceResponse<ProductSearchResult>>> GetAllProductsByPagination(int page = 1)
        {
            var response = await _productService.GetProducts(page);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }

        [HttpGet("Search-Products/{searchText}")]
        public async Task<ActionResult<ServiceResponse<List<Product>>>> SearchProducts([FromRoute] string searchText)
        {
            var response = await _productService.SearchProducts(searchText);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }
    }
}
