using AutoMapper;
using Fulfilment.Api.Models.Domain;
using Fulfilment.Api.Models.DTOs;

namespace Fulfilment.Api.Mappings;

public class FulfilmentMappingProfile : Profile
{
    public FulfilmentMappingProfile()
    {
        CreateMap<FulfilmentOrder, FulfilmentResponse>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Lines, opt => opt.MapFrom(src => src.Lines));

        CreateMap<FulfilmentLine, FulfilmentLineResponse>();

        CreateMap<InventoryItem, InventoryItemResponse>()
            .ForMember(dest => dest.QuantityAvailable,
                opt => opt.MapFrom(src => src.QuantityOnHand - src.QuantityReserved));
    }
}
