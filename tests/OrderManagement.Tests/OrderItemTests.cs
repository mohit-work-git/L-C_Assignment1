using OrderManagement.Domain;

namespace OrderManagement.Tests;

public sealed class OrderItemTests
{
    [Fact]
    public void Calculates_the_line_total_from_unit_price_and_quantity()
    {
        var item = new OrderItem("Mouse", 1000, 2, 10);

        Assert.Equal(2000, item.LineTotal);
    }

    [Fact]
    public void Deducts_the_ordered_quantity_from_available_stock()
    {
        var item = new OrderItem("Mouse", 1000, 2, 10);

        item.DeductOrderedQuantityFromStock();

        Assert.Equal(8, item.AvailableStock);
    }

    [Theory]
    [InlineData(0, 1000, true)]
    [InlineData(1, 0, true)]
    [InlineData(1, 1000, false)]
    public void Reports_whether_product_details_are_invalid(
        int quantity,
        decimal unitPrice,
        bool expectedInvalid)
    {
        var item = new OrderItem("Mouse", unitPrice, quantity, 10);

        Assert.Equal(expectedInvalid, item.HasInvalidProductDetails());
    }

    [Fact]
    public void Reports_insufficient_stock_when_quantity_exceeds_available_stock()
    {
        var item = new OrderItem("Laptop", 50000, 6, 5);

        Assert.True(item.HasInsufficientStock());
    }
}
