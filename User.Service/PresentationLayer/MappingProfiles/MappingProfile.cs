using AutoMapper;
using DataAccessLayer.Entities;
using PresentationLayer.Dtos;
using PresentationLayer.Dtos.Auth;


namespace PresentationLayer.MappingProfiles;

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