using AutoMapper;
using EcoTrade.Application.DTOs;
using EcoTrade.Core.Entities;

namespace EcoTrade.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<CreateProductDto, Product>();

           
            CreateMap<UpdateProductDto, Product>();
        }
    }
}