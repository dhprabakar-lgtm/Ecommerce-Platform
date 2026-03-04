namespace Orders.Api.Models.DTOs;

public record UpdateOrderStatusRequest
{
    public string Status { get; init; } = string.Empty;
}
