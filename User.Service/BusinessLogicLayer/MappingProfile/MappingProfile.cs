using AutoMapper;
using User.Service.BusinessLogicLayer.Models;
using User.Service.DataAccessLayer.Entities;

namespace User.Service.BusinessLogicLayer;

public class MappingProfile : Profile
{

    public MappingProfile()
    {
        CreateMap<UserModel, UserEntity>().ReverseMap();
    }

}