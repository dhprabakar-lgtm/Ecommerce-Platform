using Core;
using Microsoft.AspNetCore.Mvc;
using Payments.Api.Models.DTOs;
using Payments.Api.Services;

namespace Payments.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService) => _paymentService = paymentService;

    [HttpPost("authorize")]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> AuthorizePayment([FromBody] AuthorizePaymentRequest request, CancellationToken ct)
    {
        var result = await _paymentService.AuthorizePaymentAsync(request, ct);
        if (!result.Success) return BadRequest(result);
        return CreatedAtAction(nameof(GetPaymentById), new { id = result.Data!.Id }, result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaymentById(Guid id, CancellationToken ct)
    {
        var result = await _paymentService.GetPaymentByIdAsync(id, ct);
        if (!result.Success) return NotFound(result);
        return Ok(result);
    }

    [HttpGet("order/{orderId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaymentByOrderId(Guid orderId, CancellationToken ct)
    {
        var result = await _paymentService.GetPaymentByOrderIdAsync(orderId, ct);
        if (!result.Success) return NotFound(result);
        return Ok(result);
    }
}
