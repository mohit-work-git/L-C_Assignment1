namespace OrderManagement.Domain;

public sealed class PaymentMethod
{
    public const string Cash = "Cash";
    public const string Card = "Card";
    public const string Upi = "UPI";

    private static readonly HashSet<string> SupportedMethods = [Cash, Card, Upi];

    private PaymentMethod(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public static bool IsSupported(string? paymentMethod)
    {
        return paymentMethod is not null && SupportedMethods.Contains(paymentMethod);
    }

    public static PaymentMethod Parse(string paymentMethod)
    {
        if (!IsSupported(paymentMethod))
        {
            throw new ArgumentException(OrderMessages.InvalidPaymentMethod, nameof(paymentMethod));
        }

        return new PaymentMethod(paymentMethod);
    }
}
