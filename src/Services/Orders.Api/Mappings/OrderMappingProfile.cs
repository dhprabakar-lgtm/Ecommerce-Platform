using AutoMapper;
using Orders.Api.Models.Domain;
using Orders.Api.Models.DTOs;

namespace Orders.Api.Mappings;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Order, OrderResponse>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderLines));

        CreateMap<OrderLine, OrderLineResponse>()
            .ForMember(dest => dest.LineTotal, opt => opt.MapFrom(src => src.Quantity * src.UnitPrice));

        CreateMap<CreateOrderRequest, Order>()
            .ForMember(dest => dest.OrderLines, opt => opt.Ignore());
    }
}
