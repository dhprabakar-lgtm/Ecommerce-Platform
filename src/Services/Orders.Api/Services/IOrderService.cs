using Core;
using Orders.Api.Models.DTOs;

namespace Orders.Api.Services;

public interface IOrderService
{
    Task<ApiResponse<OrderResponse>> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<ApiResponse<OrderResponse>> GetOrderByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApiResponse<PagedResult<OrderSummaryDto>>> GetOrdersAsync(int page, int pageSize, string? status = null, CancellationToken ct = default);
    Task<ApiResponse<OrderResponse>> UpdateOrderStatusAsync(Guid id, string status, CancellationToken ct = default);
}
