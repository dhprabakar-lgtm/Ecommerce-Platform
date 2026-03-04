using AutoMapper;
using Core;
using EventBus;
using EventBus.Events;
using Fulfilment.Api.Models.Domain;
using Fulfilment.Api.Models.DTOs;
using Fulfilment.Api.Repositories;

namespace Fulfilment.Api.Services;

public interface IFulfilmentService
{
    Task<ApiResponse<FulfilmentResponse>> ReserveInventoryAsync(ReserveInventoryRequest request, CancellationToken ct = default);
    Task<ApiResponse<FulfilmentResponse>> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task<ApiResponse<List<InventoryItemResponse>>> GetInventoryLevelsAsync(CancellationToken ct = default);
}

public class FulfilmentService : IFulfilmentService
{
    private readonly IFulfilmentRepository _fulfilmentRepo;
    private readonly IInventoryRepository _inventoryRepo;
    private readonly IMapper _mapper;
    private readonly IEventBus _eventBus;
    private readonly ILogger<FulfilmentService> _logger;

    public FulfilmentService(
        IFulfilmentRepository fulfilmentRepo,
        IInventoryRepository inventoryRepo,
        IMapper mapper,
        IEventBus eventBus,
        ILogger<FulfilmentService> logger)
    {
        _fulfilmentRepo = fulfilmentRepo;
        _inventoryRepo = inventoryRepo;
        _mapper = mapper;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<ApiResponse<FulfilmentResponse>> ReserveInventoryAsync(
        ReserveInventoryRequest request, CancellationToken ct = default)
    {
        var fulfilmentOrder = new FulfilmentOrder { OrderId = request.OrderId };
        var reservedItems = new List<ReservedItem>();

        foreach (var item in request.Items)
        {
            var inventory = await _inventoryRepo.GetByProductIdAsync(item.ProductId, ct);
            if (inventory == null || !inventory.CanReserve(item.Quantity))
            {
                await _eventBus.PublishAsync(new InventoryReservationFailedEvent
                {
                    OrderId = request.OrderId,
                    Reason = $"Insufficient stock for product {item.ProductId}"
                }, ct);

                return ApiResponse<FulfilmentResponse>.Fail($"Insufficient stock for product {item.ProductId}.");
            }

            inventory.Reserve(item.Quantity);
            await _inventoryRepo.UpdateAsync(inventory, ct);

            fulfilmentOrder.AddLine(item.ProductId, item.Quantity);
            reservedItems.Add(new ReservedItem { ProductId = item.ProductId, QuantityReserved = item.Quantity });
        }

        fulfilmentOrder.MarkAsReserved();
        var created = await _fulfilmentRepo.CreateAsync(fulfilmentOrder, ct);

        await _eventBus.PublishAsync(new InventoryReservedEvent
        {
            OrderId = request.OrderId,
            FulfilmentId = created.Id,
            ReservedItems = reservedItems
        }, ct);

        _logger.LogInformation("Inventory reserved for Order {OrderId}", request.OrderId);

        var response = _mapper.Map<FulfilmentResponse>(created);
        return ApiResponse<FulfilmentResponse>.Ok(response, "Inventory reserved successfully.");
    }

    public async Task<ApiResponse<FulfilmentResponse>> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
    {
        var fulfilment = await _fulfilmentRepo.GetByOrderIdAsync(orderId, ct);
        if (fulfilment == null) return ApiResponse<FulfilmentResponse>.Fail("Fulfilment record not found.");
        return ApiResponse<FulfilmentResponse>.Ok(_mapper.Map<FulfilmentResponse>(fulfilment));
    }

    public async Task<ApiResponse<List<InventoryItemResponse>>> GetInventoryLevelsAsync(CancellationToken ct = default)
    {
        var items = await _inventoryRepo.GetAllAsync(ct);
        var response = _mapper.Map<List<InventoryItemResponse>>(items);
        return ApiResponse<List<InventoryItemResponse>>.Ok(response);
    }
}
