using AutoMapper;
using Core;
using EventBus;
using EventBus.Events;
using Payments.Api.Models.Domain;
using Payments.Api.Models.DTOs;
using Payments.Api.Repositories;

namespace Payments.Api.Services;

public interface IPaymentService
{
    Task<ApiResponse<PaymentResponse>> AuthorizePaymentAsync(AuthorizePaymentRequest request, CancellationToken ct = default);
    Task<ApiResponse<PaymentResponse>> GetPaymentByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApiResponse<PaymentResponse>> GetPaymentByOrderIdAsync(Guid orderId, CancellationToken ct = default);
}

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repository;
    private readonly IMapper _mapper;
    private readonly IEventBus _eventBus;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(IPaymentRepository repository, IMapper mapper, IEventBus eventBus, ILogger<PaymentService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<ApiResponse<PaymentResponse>> AuthorizePaymentAsync(AuthorizePaymentRequest request, CancellationToken ct = default)
    {
        // Idempotency check
        if (!string.IsNullOrEmpty(request.IdempotencyKey))
        {
            if (await _repository.IdempotencyKeyExistsAsync(request.IdempotencyKey, ct))
                return ApiResponse<PaymentResponse>.Fail("Duplicate payment request.");
        }

        var payment = new Payment
        {
            OrderId = request.OrderId,
            Amount = request.Amount,
            PaymentMethod = request.PaymentMethod,
            IdempotencyKey = request.IdempotencyKey
        };

        // Simulate payment gateway authorization
        var transactionRef = $"TXN-{Guid.NewGuid():N}"[..20];
        payment.MarkAsAuthorized(transactionRef);

        var created = await _repository.CreateAsync(payment, ct);

        // Publish payment completed event
        await _eventBus.PublishAsync(new PaymentCompletedEvent
        {
            OrderId = created.OrderId,
            PaymentId = created.Id,
            Amount = created.Amount,
            TransactionReference = transactionRef
        }, ct);

        _logger.LogInformation("Payment {PaymentId} authorized for Order {OrderId}", created.Id, created.OrderId);

        var response = _mapper.Map<PaymentResponse>(created);
        return ApiResponse<PaymentResponse>.Ok(response, "Payment authorized successfully.");
    }

    public async Task<ApiResponse<PaymentResponse>> GetPaymentByIdAsync(Guid id, CancellationToken ct = default)
    {
        var payment = await _repository.GetByIdAsync(id, ct);
        if (payment == null) return ApiResponse<PaymentResponse>.Fail("Payment not found.");
        return ApiResponse<PaymentResponse>.Ok(_mapper.Map<PaymentResponse>(payment));
    }

    public async Task<ApiResponse<PaymentResponse>> GetPaymentByOrderIdAsync(Guid orderId, CancellationToken ct = default)
    {
        var payment = await _repository.GetByOrderIdAsync(orderId, ct);
        if (payment == null) return ApiResponse<PaymentResponse>.Fail("No payment found for this order.");
        return ApiResponse<PaymentResponse>.Ok(_mapper.Map<PaymentResponse>(payment));
    }
}
