using AutoMapper;
using DTOs;
using Repository.Models;

namespace WebApi
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<Category,CategoryDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<Order, OrderDtoGet>().ReverseMap();
            CreateMap<Order, OrderDtoPost>().ReverseMap();
        }


    }
}
