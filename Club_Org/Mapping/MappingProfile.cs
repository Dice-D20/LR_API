using AutoMapper;
using Club_Org.Models;
using Club_Org.DTO;
using Club_Org.DTOs;
namespace Club_Org.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<Club, ClubDto>().ReverseMap();
            CreateMap<Membership, MembershipDto>().ReverseMap();
        }
    }
}
