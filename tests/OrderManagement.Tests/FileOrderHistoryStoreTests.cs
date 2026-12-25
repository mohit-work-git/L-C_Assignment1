using OrderManagement.Domain;
using OrderManagement.Infrastructure;

namespace OrderManagement.Tests;

public sealed class FileOrderHistoryStoreTests
{
    [Fact]
    public void Appends_order_details_in_the_original_comma_separated_format()
    {
        var filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + "-order-history.txt");
        var store = new FileOrderHistoryStore(filePath);

        try
        {
            store.Append(new OrderHistoryRecord
            {
                OrderId = "order-123",
                CustomerName = "Rahul",
                Email = "rahul@example.com",
                FinalAmount = 46800.00m
            });

            var contents = File.ReadAllText(filePath);
            Assert.Equal("order-123,Rahul,rahul@example.com," + 46800.00m + Environment.NewLine, contents);
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
