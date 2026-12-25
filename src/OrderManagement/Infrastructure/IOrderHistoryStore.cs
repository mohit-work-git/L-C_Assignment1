using OrderManagement.Domain;

namespace OrderManagement.Infrastructure;

public interface IOrderHistoryStore
{
    void Append(OrderHistoryRecord record);
}
