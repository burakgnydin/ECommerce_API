using AutoMapper;
using ECommerce_API.Entities;
using ECommerce_API.Entities.DTO;

namespace ECommerce_API.MappingProfile
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<ProductDto, Product>().ReverseMap();
            CreateMap<CategoryDto, Category>().ReverseMap();
        }
    }
}
