using OrderManagement.Domain;
using OrderManagement.Infrastructure;

namespace OrderManagement.Tests.Fakes;

internal sealed class InMemoryOrderHistoryStore : IOrderHistoryStore
{
    public List<string> Lines { get; } = [];

    public void Append(OrderHistoryRecord record)
    {
        Lines.Add(record.OrderId + "," + record.CustomerName + "," + record.Email + "," + record.FinalAmount);
    }
}
