namespace Payments.Api.Models.DTOs;

public record AuthorizePaymentRequest
{
    public Guid OrderId { get; init; }
    public decimal Amount { get; init; }
    public string PaymentMethod { get; init; } = string.Empty;
    public string IdempotencyKey { get; init; } = string.Empty;
}

public record PaymentResponse
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public decimal Amount { get; init; }
    public string Status { get; init; } = string.Empty;
    public string? TransactionReference { get; init; }
    public string PaymentMethod { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}
