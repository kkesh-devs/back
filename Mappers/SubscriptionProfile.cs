using AutoMapper;
using KKESH_ROP.DTO.Subscription;
using KKESH_ROP.Models;

namespace KKESH_ROP.Mappers
{
    public class SubscriptionProfile : Profile
    {
        public SubscriptionProfile()
        {
            CreateMap<Subscription, SubscriptionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src._id.ToString()));

            CreateMap<CreateSubscriptionDto, Subscription>()
                .ForMember(dest => dest._id, opt => opt.Ignore());

            CreateMap<UpdateSubscriptionDto, Subscription>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}