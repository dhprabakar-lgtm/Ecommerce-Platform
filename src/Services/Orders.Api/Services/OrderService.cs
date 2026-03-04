using AutoMapper;
using Core;
using EventBus;
using EventBus.Events;
using Orders.Api.Models.Domain;
using Orders.Api.Models.DTOs;
using Orders.Api.Repositories;

namespace Orders.Api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderReadRepository _readRepository;
    private readonly IMapper _mapper;
    private readonly IEventBus _eventBus;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orderRepository,
        IOrderReadRepository readRepository,
        IMapper mapper,
        IEventBus eventBus,
        ILogger<OrderService> logger)
    {
        _orderRepository = orderRepository;
        _readRepository = readRepository;
        _mapper = mapper;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<ApiResponse<OrderResponse>> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        // Idempotency check
        if (!string.IsNullOrEmpty(request.IdempotencyKey))
        {
            var exists = await _orderRepository.IdempotencyKeyExistsAsync(request.IdempotencyKey, ct);
            if (exists)
            {
                _logger.LogWarning("Duplicate order submission detected for idempotency key: {Key}", request.IdempotencyKey);
                return ApiResponse<OrderResponse>.Fail("Duplicate request. Order already submitted with this idempotency key.");
            }
        }

        var order = new Order
        {
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName,
            IdempotencyKey = request.IdempotencyKey
        };

        foreach (var item in request.Items)
        {
            order.AddLine(item.ProductId, item.ProductName, item.Quantity, item.UnitPrice);
        }

        var created = await _orderRepository.CreateAsync(order, ct);

        // Record idempotency
        if (!string.IsNullOrEmpty(request.IdempotencyKey))
        {
            await _orderRepository.RecordIdempotencyAsync(request.IdempotencyKey, nameof(CreateOrderRequest), ct);
        }

        // Publish integration event
        await _eventBus.PublishAsync(new OrderSubmittedEvent
        {
            OrderId = created.Id,
            CustomerId = created.CustomerId,
            TotalAmount = created.TotalAmount,
            Items = created.OrderLines.Select(ol => new OrderItemEvent
            {
                ProductId = ol.ProductId,
                ProductName = ol.ProductName,
                Quantity = ol.Quantity,
                UnitPrice = ol.UnitPrice
            }).ToList()
        }, ct);

        var response = _mapper.Map<OrderResponse>(created);
        return ApiResponse<OrderResponse>.Ok(response, "Order created successfully.");
    }

    public async Task<ApiResponse<OrderResponse>> GetOrderByIdAsync(Guid id, CancellationToken ct = default)
    {
        // Use Dapper read repository for optimized read
        var order = await _readRepository.GetOrderDetailAsync(id, ct);
        if (order == null)
            return ApiResponse<OrderResponse>.Fail("Order not found.");

        return ApiResponse<OrderResponse>.Ok(order);
    }

    public async Task<ApiResponse<PagedResult<OrderSummaryDto>>> GetOrdersAsync(
        int page, int pageSize, string? status = null, CancellationToken ct = default)
    {
        var result = await _readRepository.GetOrderSummariesAsync(page, pageSize, status, ct);
        return ApiResponse<PagedResult<OrderSummaryDto>>.Ok(result);
    }

    public async Task<ApiResponse<OrderResponse>> UpdateOrderStatusAsync(Guid id, string status, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetByIdAsync(id, ct);
        if (order == null)
            return ApiResponse<OrderResponse>.Fail("Order not found.");

        if (!Enum.TryParse<OrderStatus>(status, true, out var newStatus))
            return ApiResponse<OrderResponse>.Fail($"Invalid status: {status}");

        switch (newStatus)
        {
            case OrderStatus.Paid: order.MarkAsPaid(); break;
            case OrderStatus.Fulfilled: order.MarkAsFulfilled(); break;
            case OrderStatus.Cancelled: order.Cancel(); break;
            default: order.Status = newStatus; break;
        }

        await _orderRepository.UpdateAsync(order, ct);
        var response = _mapper.Map<OrderResponse>(order);
        return ApiResponse<OrderResponse>.Ok(response, "Order status updated.");
    }
}
