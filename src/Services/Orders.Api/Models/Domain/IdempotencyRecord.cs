using Core;

namespace Orders.Api.Models.Domain;

// This entity is used to track processed commands for idempotency purposes. It stores a unique key (e.g., an idempotency key from the client) and the type of command processed, along with a timestamp. This allows the system to quickly check if a command has already been processed and prevent duplicate processing.
public class IdempotencyRecord : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string CommandType { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}
