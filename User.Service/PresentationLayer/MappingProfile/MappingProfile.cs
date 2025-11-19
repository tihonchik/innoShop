using AutoMapper;
using User.Service.DataAccessLayer.Entities;
using User.Service.PresentationLayer.Dtos;


namespace User.Service.PresentationLayer;

public class MappingProfile : Profile
{

    public MappingProfile()
    {

        CreateMap<UserCreatedWithIdDto, UserEntity>().ReverseMap();
        CreateMap<UserCreatedWithoutIdDto, UserEntity>().ReverseMap();
        CreateMap<UserCreatingDto, UserEntity>();

        CreateMap<RegisterDto, UserEntity>();
        CreateMap<LoginDto, UserEntity>();
    }

}