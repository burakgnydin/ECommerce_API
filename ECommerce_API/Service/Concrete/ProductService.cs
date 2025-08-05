using AutoMapper;
using ECommerce_API.DataContext;
using ECommerce_API.Entities;
using ECommerce_API.Entities.DTO;
using ECommerce_API.Entities.Models;
using ECommerce_API.Service.Abstract;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_API.Service.Concrete
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public ProductService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ServiceResponse<ProductDto>> AddProduct(ProductDto productDto)
        {
            var result = await _context.Products.FirstOrDefaultAsync(x => x.ProductName.ToLower().Equals(productDto.ProductName.ToLower()));

            if (result == null)
            {
                var obj = _mapper.Map<ProductDto, Product>(productDto);
                var addedObj = _context.Products.Add(obj);
                await _context.SaveChangesAsync();
                var response = _mapper.Map<Product, ProductDto>(addedObj.Entity);
                return new ServiceResponse<ProductDto>
                {
                    Data = productDto,
                    Message = "Product is added",
                    Success = true
                };
            }

            return new ServiceResponse<ProductDto>
            {
                Message = "Product already exists",
                Success = false
            };

        }

        public async Task<ServiceResponse<int>> DeleteProduct(int id)
        {
            var result = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (result == null)
            {
                return new ServiceResponse<int>
                {
                    Success = false,
                    Message = "Product not found"
                };
            }
            else
            {
                _context.Products.Remove(result);
                await _context.SaveChangesAsync();
                return new ServiceResponse<int>
                {
                    Data = id,
                    Success = true,
                    Message = "Product deleted successfully"
                };
            }
        }


        public async Task<ServiceResponse<IEnumerable<ProductDto>>> GetAllProducts()
        {
            var response = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(_context.Products);
            return new ServiceResponse<IEnumerable<ProductDto>>
            {
                Data = response,
                Message = "Products retrieved successfully"
            };
        }

        public async Task<ServiceResponse<ProductDto>> GetProduct(string productName)
        {
            var result = await _context.Products.FirstOrDefaultAsync(x => x.ProductName.ToLower().Equals(productName.ToLower()));
            var response = _mapper.Map<Product,ProductDto>(result);
            if (response == null)
            {
                return new ServiceResponse<ProductDto>
                {
                    Success = false,
                    Message = "Product not found"
                };
            }
            return new ServiceResponse<ProductDto>
            {
                Success = true,
                Data = response,
            };
        }

        public async Task<ServiceResponse<ProductSearchResult>> GetProducts(int page)
        {
            var pageResults = 3f;
            var result = await _context.Products.ToListAsync();
            var pageCount = Math.Ceiling((result).Count / pageResults);
            var products = await _context.Products.Skip((page-1)*(int)pageResults).Take((int)pageResults).ToListAsync();
            var response = new ServiceResponse<ProductSearchResult>
            {
                Data = new ProductSearchResult
                {
                    Products = products,
                    Pages = (int)pageCount,
                    currentPage = page
                }
            };
            return response;
        }


        public async Task<ServiceResponse<List<Product>>> GetProductsByCategory(int categoryId)
        {
            var result = await _context.Products.Where(x => x.Id == categoryId).ToListAsync();
            if (result == null)
            {
                return new ServiceResponse<List<Product>>
                {
                    Success = false,
                    Message = "No products found for this category"
                };
            }
            return new ServiceResponse<List<Product>>
            {
                Data = result,
                Success = true
            };
        }

        public async Task<ServiceResponse<List<Product>>> SearchProducts(string searchtext)
        {
            var result = await _context.Products
                .Where(x => x.ProductName.ToLower().Contains(searchtext.ToLower()) || 
                            x.Description.ToLower().Contains(searchtext.ToLower())).OrderByDescending(x => x.Price)
                .ToListAsync();

            var response = new ServiceResponse<List<Product>>
            {
                Data = result,
                Success = true
            };
            return response;
        }

        public async Task<ServiceResponse<ProductDto>> UpdateProduct(ProductDto productDto)
        {
            var obj = await _context.Products.FirstOrDefaultAsync(x => x.Id == productDto.Id);
            if (obj == null)
            {
                return new ServiceResponse<ProductDto>
                {
                    Success = false,
                    Message = "Product not found"
                };
            }
            else
            {
                obj.ProductName = productDto.ProductName;
                obj.Description = productDto.Description;
                obj.Price = productDto.Price;
                _context.Products.Update(obj);
                await _context.SaveChangesAsync();
                var response = _mapper.Map<Product, ProductDto>(obj);
                return new ServiceResponse<ProductDto>
                {
                    Data = response,
                    Success = true,
                    Message = "Product updated successfully"
                };
            }
        }
    }
}
