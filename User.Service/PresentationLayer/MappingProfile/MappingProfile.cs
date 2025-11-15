using AutoMapper;
using User.Service.BusinessLogicLayer.Models;
using User.Service.DataAccessLayer.Entities;
using User.Service.PresentationLayer.Dtos;


namespace User.Service.PresentationLayer;

public class MappingProfile : Profile
{

    public MappingProfile()
    {
        CreateMap<UserCreatedDto, UserModel>().ReverseMap();
        CreateMap<UserCreatingDto, UserModel>();

        CreateMap<UserCreatedDto, UserEntity>().ReverseMap();
        CreateMap<UserCreatingDto, UserEntity>();

        CreateMap<RegisterDto, UserEntity>();
        CreateMap<LoginDto, UserEntity>();
    }

}