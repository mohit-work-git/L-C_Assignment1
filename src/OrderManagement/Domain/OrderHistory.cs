namespace OrderManagement.Domain;

public sealed class OrderHistory
{
    private readonly List<string> entries = [];

    public void Record(OrderHistoryRecord record)
    {
        entries.Add(record.OrderId + " - " + record.CustomerName + " - " + record.FinalAmount);
    }

    public IReadOnlyList<string> GetEntries()
    {
        return entries;
    }
}
