namespace OrderManagement.Domain;

public sealed class OrderRequest
{
    public required IReadOnlyList<OrderItem>? Items { get; init; }

    public required string? CustomerName { get; init; }

    public required string? Email { get; init; }

    public required string? Address { get; init; }

    public required string? PaymentMethod { get; init; }

    public required string? DiscountCode { get; init; }

    public required bool ShouldSendConfirmationEmail { get; init; }

    public required bool ShouldUpdateInventory { get; init; }
}
