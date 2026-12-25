using OrderManagement.Domain;

namespace OrderManagement.Application;

public sealed class OrderPricingCalculator
{
    public OrderTotals Calculate(IReadOnlyList<OrderItem> items, string? discountCode)
    {
        var subtotal = CalculateSubtotal(items);
        var discount = DiscountCatalog.CalculateDiscount(subtotal, discountCode);
        var finalAmount = subtotal - discount;

        return new OrderTotals(subtotal, discount, finalAmount);
    }

    private static decimal CalculateSubtotal(IReadOnlyList<OrderItem> items)
    {
        decimal subtotal = 0;

        foreach (var item in items)
        {
            subtotal += item.LineTotal;
        }

        return subtotal;
    }
}
