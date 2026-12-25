using OrderManagement.Infrastructure;

namespace OrderManagement.Tests.Fakes;

internal sealed class FixedOrderIdGenerator : IOrderIdGenerator
{
    public const string OrderId = "order-123";

    public string Create()
    {
        return OrderId;
    }
}
