using AutoMapper;
using KKESH_ROP.DTO.Screening;
using KKESH_ROP.Models;

namespace KKESH_ROP.Mappers;

public class ScreeningProfile :  Profile
{
    public ScreeningProfile()
    {
        CreateMap<Screening, ScreeningDto>()
            .ForMember(dest => dest._id, opt => opt.MapFrom(src => src._id.ToString()));

        CreateMap<CreateScreeningDto, Screening>().ForMember(dest => dest._id, opt => opt.Ignore());
        
        CreateMap<UpdateScreeningDto, Screening>()
            .ForMember(dest => dest._id, opt => opt.Ignore());
    }
}