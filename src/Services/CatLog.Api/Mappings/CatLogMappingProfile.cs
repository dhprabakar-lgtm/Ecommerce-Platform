using AutoMapper;
using CatLog.Api.Models.Domain;
using CatLog.Api.Models.DTOs;

namespace CatLog.Api.Mappings;

public class CatLogMappingProfile : Profile
{
    public CatLogMappingProfile()
    {
        CreateMap<OrderSummaryView, OrderSummaryResponse>();
    }
}
