using AutoMapper;
using Product.Service.DataAccessLayer.Entities;

namespace Product.Service.DataAccessLayer.MappingProfile;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ProductEntity, ProductModel>().ReverseMap();
    }
}
