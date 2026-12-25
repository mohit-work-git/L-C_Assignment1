namespace OrderManagement.Infrastructure;

public sealed class GuidOrderIdGenerator : IOrderIdGenerator
{
    public string Create()
    {
        return Guid.NewGuid().ToString();
    }
}
