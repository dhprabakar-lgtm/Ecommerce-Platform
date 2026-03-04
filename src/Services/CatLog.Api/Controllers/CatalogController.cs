using AutoMapper;
using CatLog.Api.Models.DTOs;
using CatLog.Api.Repositories;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace CatLog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly ICatLogRepository _repository;
    private readonly IMapper _mapper;

    public CatalogController(ICatLogRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <summary>
    /// Get all order summaries (Read Model)
    /// </summary>
    [HttpGet("orders")]
    [ProducesResponseType(typeof(ApiResponse<List<OrderSummaryResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrderSummaries(CancellationToken ct)
    {
        var views = await _repository.GetAllAsync(ct);
        var response = _mapper.Map<List<OrderSummaryResponse>>(views);
        return Ok(ApiResponse<List<OrderSummaryResponse>>.Ok(response));
    }

    /// <summary>
    /// Get order summary by Order ID (Read Model)
    /// </summary>
    [HttpGet("orders/{orderId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<OrderSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrderSummary(Guid orderId, CancellationToken ct)
    {
        var view = await _repository.GetByOrderIdAsync(orderId, ct);
        if (view == null)
            return NotFound(ApiResponse<OrderSummaryResponse>.Fail("Order summary not found."));

        return Ok(ApiResponse<OrderSummaryResponse>.Ok(_mapper.Map<OrderSummaryResponse>(view)));
    }
}
