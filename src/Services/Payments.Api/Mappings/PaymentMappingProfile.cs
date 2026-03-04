using AutoMapper;
using Payments.Api.Models.Domain;
using Payments.Api.Models.DTOs;

namespace Payments.Api.Mappings;

public class PaymentMappingProfile : Profile
{
    public PaymentMappingProfile()
    {
        CreateMap<Payment, PaymentResponse>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
    }
}
