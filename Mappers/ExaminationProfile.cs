using AutoMapper;
using KKESH_ROP.DTO.Examination;
using KKESH_ROP.Models;

namespace KKESH_ROP.Mappers;

public class ExaminationProfile : Profile
{
    public ExaminationProfile()
    {
        // ================= EyeExamination =================
        CreateMap<EyeExamination, EyeExaminationDto>();
        CreateMap<CreateEyeExaminationDto, EyeExamination>();

        CreateMap<UpdateEyeExaminationDto, EyeExamination>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

        // ================= Examination =================
        CreateMap<Examination, ExaminationDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s._id.ToString()));

        // Simplified mappings: current DTOs only expose LeftEye & RightEye at root level
        CreateMap<CreateExaminationDto, Examination>();

        CreateMap<UpdateExaminationDto, Examination>()
            .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));
    }
}
