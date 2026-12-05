using AutoMapper;
using Database.Entities;
using User.Application.Cqrs.Register;

namespace User.Application.Mapping;

public sealed class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<RegisterInfo, UserEntity>()
            .ForMember(user => user.Id, options => options.Ignore())
            .ForMember(user => user.Password, options => options.Ignore())
            .ForMember(user => user.Favorites, options => options.Ignore())
            .ForMember(user => user.RefreshTokens, options => options.Ignore());
    }
}
