using OrderManagement.Domain;

namespace OrderManagement.Tests;

public sealed class DiscountCatalogTests
{
    [Theory]
    [InlineData(DiscountCatalog.SaveTenPercentCode, 1000, 100)]
    [InlineData(DiscountCatalog.SaveTwentyPercentCode, 1000, 200)]
    [InlineData(DiscountCatalog.WelcomeCode, 1000, 50)]
    [InlineData("UNKNOWN", 1000, 0)]
    [InlineData(null, 1000, 0)]
    [InlineData("save10", 1000, 0)]
    public void Calculates_the_discount_for_the_given_code(
        string? discountCode,
        decimal subtotal,
        decimal expectedDiscount)
    {
        var discount = DiscountCatalog.CalculateDiscount(subtotal, discountCode);

        Assert.Equal(expectedDiscount, discount);
    }
}
