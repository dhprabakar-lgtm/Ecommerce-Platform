using Core;
using Fulfilment.Api.Models.DTOs;
using Fulfilment.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fulfilment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FulfilmentController : ControllerBase
{
    private readonly IFulfilmentService _service;

    public FulfilmentController(IFulfilmentService service) => _service = service;

    [HttpPost("reserve")]
    [ProducesResponseType(typeof(ApiResponse<FulfilmentResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> ReserveInventory([FromBody] ReserveInventoryRequest request, CancellationToken ct)
    {
        var result = await _service.ReserveInventoryAsync(request, ct);
        if (!result.Success) return BadRequest(result);
        return CreatedAtAction(nameof(GetByOrderId), new { orderId = request.OrderId }, result);
    }

    [HttpGet("order/{orderId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<FulfilmentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByOrderId(Guid orderId, CancellationToken ct)
    {
        var result = await _service.GetByOrderIdAsync(orderId, ct);
        if (!result.Success) return NotFound(result);
        return Ok(result);
    }

    [HttpGet("inventory")]
    [ProducesResponseType(typeof(ApiResponse<List<InventoryItemResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInventoryLevels(CancellationToken ct)
    {
        var result = await _service.GetInventoryLevelsAsync(ct);
        return Ok(result);
    }
}
