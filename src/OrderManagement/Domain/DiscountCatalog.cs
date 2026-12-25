namespace OrderManagement.Domain;

public static class DiscountCatalog
{
    public const string SaveTenPercentCode = "SAVE10";
    public const string SaveTwentyPercentCode = "SAVE20";
    public const string WelcomeCode = "WELCOME";

    private const decimal NoDiscountAmount = 0m;
    private const decimal SaveTenPercentRate = 0.10m;
    private const decimal SaveTwentyPercentRate = 0.20m;
    private const decimal WelcomeRate = 0.05m;

    private static readonly Dictionary<string, decimal> RatesByCode = new()
    {
        [SaveTenPercentCode] = SaveTenPercentRate,
        [SaveTwentyPercentCode] = SaveTwentyPercentRate,
        [WelcomeCode] = WelcomeRate
    };

    public static decimal CalculateDiscount(decimal subtotal, string? discountCode)
    {
        if (discountCode is null || !RatesByCode.TryGetValue(discountCode, out var discountRate))
        {
            return NoDiscountAmount;
        }

        return subtotal * discountRate;
    }
}
