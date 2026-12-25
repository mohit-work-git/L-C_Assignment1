using OrderManagement.Domain;

namespace OrderManagement.Tests;

public sealed class PaymentMethodTests
{
    [Theory]
    [InlineData(PaymentMethod.Cash, true)]
    [InlineData(PaymentMethod.Card, true)]
    [InlineData(PaymentMethod.Upi, true)]
    [InlineData("upi", false)]
    [InlineData(null, false)]
    public void Reports_whether_a_payment_method_is_supported(string? paymentMethod, bool expectedSupported)
    {
        Assert.Equal(expectedSupported, PaymentMethod.IsSupported(paymentMethod));
    }

    [Fact]
    public void Rejects_an_unsupported_payment_method()
    {
        var exception = Assert.Throws<ArgumentException>(() => PaymentMethod.Parse("Bitcoin"));

        Assert.Equal("paymentMethod", exception.ParamName);
    }
}
