namespace OrderManagement.Domain;

public sealed class OrderTotals
{
    public OrderTotals(decimal subtotal, decimal discount, decimal finalAmount)
    {
        Subtotal = subtotal;
        Discount = discount;
        FinalAmount = finalAmount;
    }

    public decimal Subtotal { get; }

    public decimal Discount { get; }

    public decimal FinalAmount { get; }
}
