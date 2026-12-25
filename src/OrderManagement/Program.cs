using OrderManagement.Application;
using OrderManagement.Domain;
using OrderManagement.Infrastructure;
using OrderManagement.Presentation;

namespace OrderManagement;

internal static class Program
{
    private static void Main()
    {
        var items = CreateSampleOrderItems();
        var processor = CreateOrderProcessor();
        var request = CreateSampleOrderRequest(items);

        var total = processor.ProcessOrder(request);

        Console.WriteLine("Returned Total: " + total);
        processor.ShowOrderHistory();
        Console.ReadLine();
    }

    private static OrderProcessor CreateOrderProcessor()
    {
        var output = Console.Out;
        var dependencies = new OrderProcessorDependencies
        {
            View = new ConsoleOrderView(output),
            HistoryStore = new FileOrderHistoryStore(FileOrderHistoryStore.DefaultFileName),
            EmailNotifier = new ConsoleEmailNotifier(output),
            OrderIdGenerator = new GuidOrderIdGenerator(),
            OrderHistory = new OrderHistory(),
            Validator = new OrderValidator(),
            PricingCalculator = new OrderPricingCalculator()
        };

        return new OrderProcessor(dependencies);
    }

    private static List<OrderItem> CreateSampleOrderItems()
    {
        return
        [
            new OrderItem("Laptop", 50000, 1, 5),
            new OrderItem("Mouse", 1000, 2, 10)
        ];
    }

    private static OrderRequest CreateSampleOrderRequest(List<OrderItem> items)
    {
        return new OrderRequest
        {
            Items = items,
            CustomerName = "Rahul",
            Email = "rahul@example.com",
            Address = "Patna, Bihar",
            PaymentMethod = PaymentMethod.Upi,
            DiscountCode = DiscountCatalog.SaveTenPercentCode,
            ShouldSendConfirmationEmail = true,
            ShouldUpdateInventory = true
        };
    }
}
