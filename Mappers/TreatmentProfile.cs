using AutoMapper;
using KKESH_ROP.DTO.Treatment;
using KKESH_ROP.Models;

namespace KKESH_ROP.Mappers;

public class TreatmentProfile : Profile
{
    public TreatmentProfile()
    {
        CreateMap<Treatment, TreatmentDto>()
            .ForMember(dest => dest._id, opt => opt.MapFrom(src => src._id.ToString()));

        CreateMap<CreateTreatmentDto, Treatment>()
            .ForMember(dest => dest._id, opt => opt.Ignore());

        CreateMap<UpdateTreatmentDto, Treatment>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
    }
}