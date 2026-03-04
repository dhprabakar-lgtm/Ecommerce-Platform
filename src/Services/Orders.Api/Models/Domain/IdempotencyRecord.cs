using Core;

namespace Orders.Api.Models.Domain;

public class IdempotencyRecord : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string CommandType { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}
