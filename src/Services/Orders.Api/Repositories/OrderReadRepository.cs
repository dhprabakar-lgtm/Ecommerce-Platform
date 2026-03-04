using Core;
using Dapper;
using Microsoft.Data.SqlClient;
using Orders.Api.Models.DTOs;

namespace Orders.Api.Repositories;

public interface IOrderReadRepository
{
    Task<PagedResult<OrderSummaryDto>> GetOrderSummariesAsync(int page, int pageSize, string? status = null, CancellationToken ct = default);
    Task<OrderResponse?> GetOrderDetailAsync(Guid orderId, CancellationToken ct = default);
}

public class OrderReadRepository : IOrderReadRepository
{
    private readonly string _connectionString;

    public OrderReadRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("OrderDb")
            ?? throw new InvalidOperationException("OrderDb connection string not configured.");
    }

    public async Task<PagedResult<OrderSummaryDto>> GetOrderSummariesAsync(
        int page, int pageSize, string? status = null, CancellationToken ct = default)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        var whereClause = status != null ? "WHERE o.Status = @Status" : "";

        var countSql = $"SELECT COUNT(*) FROM Orders o {whereClause}";
        var totalCount = await connection.ExecuteScalarAsync<int>(countSql, new { Status = status });

        var sql = $@"
            SELECT 
                o.Id AS OrderId,
                o.CustomerName,
                o.Status,
                o.TotalAmount,
                (SELECT COUNT(*) FROM OrderLines ol WHERE ol.OrderId = o.Id) AS ItemCount,
                o.CreatedAt
            FROM Orders o
            {whereClause}
            ORDER BY o.CreatedAt DESC
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY";

        var items = (await connection.QueryAsync<OrderSummaryDto>(sql, new
        {
            Status = status,
            Skip = (page - 1) * pageSize,
            Take = pageSize
        })).ToList();

        return new PagedResult<OrderSummaryDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<OrderResponse?> GetOrderDetailAsync(Guid orderId, CancellationToken ct = default)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        var sql = @"
            SELECT o.Id, o.CustomerId, o.CustomerName, o.Status, o.TotalAmount, o.CreatedAt
            FROM Orders o WHERE o.Id = @OrderId;
            SELECT ol.Id, ol.ProductId, ol.ProductName, ol.Quantity, ol.UnitPrice, (ol.Quantity * ol.UnitPrice) AS LineTotal
            FROM OrderLines ol WHERE ol.OrderId = @OrderId;";

        using var multi = await connection.QueryMultipleAsync(sql, new { OrderId = orderId });
        var order = await multi.ReadSingleOrDefaultAsync<OrderResponse>();
        if (order == null) return null;

        var lines = (await multi.ReadAsync<OrderLineResponse>()).ToList();
        return order with { Items = lines };
    }
}
