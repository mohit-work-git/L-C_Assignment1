using OrderManagement.Domain;

namespace OrderManagement.Infrastructure;

public sealed class FileOrderHistoryStore : IOrderHistoryStore
{
    public const string DefaultFileName = "order-history.txt";

    private readonly string filePath;

    public FileOrderHistoryStore(string filePath)
    {
        this.filePath = filePath;
    }

    public void Append(OrderHistoryRecord record)
    {
        var historyLine =
            record.OrderId + "," +
            record.CustomerName + "," +
            record.Email + "," +
            record.FinalAmount +
            Environment.NewLine;
        File.AppendAllText(filePath, historyLine);
    }
}
