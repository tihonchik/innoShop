using AutoMapper;
using Product.Service.DataAccessLayer.Entities;
using Product.Service.PresentationLayer.Dtos;

namespace Product.Service.PresentationLayer.MappingProfiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ProductCreatedDto, ProductEntity>().ReverseMap();
        CreateMap<ProductCreatingDto, ProductEntity>();
    }
}