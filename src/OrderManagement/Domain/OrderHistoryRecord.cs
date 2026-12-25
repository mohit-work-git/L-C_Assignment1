namespace OrderManagement.Domain;

public sealed class OrderHistoryRecord
{
    public required string OrderId { get; init; }

    public required string? CustomerName { get; init; }

    public required string? Email { get; init; }

    public required decimal FinalAmount { get; init; }
}
