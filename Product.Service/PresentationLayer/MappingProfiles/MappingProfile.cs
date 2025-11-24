using AutoMapper;
using DataAccessLayer.Entities;
using PresentationLayer.Dtos;

namespace PresentationLayer.MappingProfiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ProductCreatedDto, ProductEntity>().ReverseMap();
        CreateMap<ProductCreatingDto, ProductEntity>();
    }
}