using Core;

namespace Payments.Api.Models.Domain;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? TransactionReference { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? IdempotencyKey { get; set; }
    public string? FailureReason { get; set; }

    public void MarkAsAuthorized(string transactionRef)
    {
        Status = PaymentStatus.Authorized;
        TransactionReference = transactionRef;
    }

    public void MarkAsCaptured() => Status = PaymentStatus.Captured;

    public void MarkAsFailed(string reason)
    {
        Status = PaymentStatus.Failed;
        FailureReason = reason;
    }
}

public enum PaymentStatus
{
    Pending = 0,
    Authorized = 1,
    Captured = 2,
    Failed = 3,
    Refunded = 4
}
