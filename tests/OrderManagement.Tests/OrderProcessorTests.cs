using OrderManagement.Application;
using OrderManagement.Domain;
using OrderManagement.Tests.Fakes;

namespace OrderManagement.Tests;

public sealed class OrderProcessorTests
{
    private const decimal SampleOrderFinalAmount = 46800.00m;

    [Fact]
    public void Processes_the_sample_order_and_returns_the_discounted_total()
    {
        var fixture = new OrderProcessorFixture();
        var items = CreateSampleItems();
        var request = CreateRequest(items);

        var total = fixture.Processor.ProcessOrder(request);

        Assert.Equal(SampleOrderFinalAmount, total);
        Assert.Contains("Laptop | 1 | 50000 | 50000", fixture.View.Output);
        Assert.Contains("Mouse | 2 | 1000 | 2000", fixture.View.Output);
        Assert.Contains("Subtotal: 52000", fixture.View.Output);
        Assert.Contains("Discount: " + 5200.00m, fixture.View.Output);
        Assert.Contains("Final Amount: " + SampleOrderFinalAmount, fixture.View.Output);
        Assert.Contains("Order ID: " + FixedOrderIdGenerator.OrderId, fixture.View.Output);
        Assert.Contains(OrderMessages.ProcessingSucceeded, fixture.View.Output);
    }

    [Fact]
    public void Returns_zero_and_prints_an_error_when_items_are_missing()
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(items: null);

        var total = fixture.Processor.ProcessOrder(request);

        Assert.Equal(0, total);
        Assert.Contains(OrderMessages.EmptyItems, fixture.View.Output);
        Assert.Empty(fixture.HistoryStore.Lines);
    }

    [Fact]
    public void Returns_zero_when_the_item_list_is_empty()
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest([]);

        var total = fixture.Processor.ProcessOrder(request);

        Assert.Equal(0, total);
        Assert.Contains(OrderMessages.EmptyItems, fixture.View.Output);
    }

    [Theory]
    [InlineData(null, "rahul@example.com", "Patna, Bihar", OrderMessages.CustomerNameRequired)]
    [InlineData("", "rahul@example.com", "Patna, Bihar", OrderMessages.CustomerNameRequired)]
    [InlineData("Rahul", null, "Patna, Bihar", OrderMessages.EmailRequired)]
    [InlineData("Rahul", "", "Patna, Bihar", OrderMessages.EmailRequired)]
    [InlineData("Rahul", "rahul@example.com", null, OrderMessages.AddressRequired)]
    [InlineData("Rahul", "rahul@example.com", "", OrderMessages.AddressRequired)]
    public void Returns_zero_when_customer_details_are_missing(
        string? customerName,
        string? email,
        string? address,
        string expectedMessage)
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(CreateSampleItems(), customerName, email, address);

        var total = fixture.Processor.ProcessOrder(request);

        Assert.Equal(0, total);
        Assert.Contains(expectedMessage, fixture.View.Output);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Bitcoin")]
    [InlineData("upi")]
    public void Returns_zero_when_the_payment_method_is_unsupported(string? paymentMethod)
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(CreateSampleItems(), paymentMethod: paymentMethod);

        var total = fixture.Processor.ProcessOrder(request);

        Assert.Equal(0, total);
        Assert.Contains(OrderMessages.InvalidPaymentMethod, fixture.View.Output);
    }

    [Theory]
    [InlineData(0, 1000)]
    [InlineData(-1, 1000)]
    [InlineData(1, 0)]
    [InlineData(1, -5)]
    public void Returns_zero_when_product_details_are_invalid(int quantity, decimal unitPrice)
    {
        var fixture = new OrderProcessorFixture();
        var items = new List<OrderItem> { new("Mouse", unitPrice, quantity, 10) };
        var request = CreateRequest(items);

        var total = fixture.Processor.ProcessOrder(request);

        Assert.Equal(0, total);
        Assert.Contains(OrderMessages.InvalidProductDetails, fixture.View.Output);
    }

    [Fact]
    public void Returns_zero_when_stock_is_insufficient()
    {
        var fixture = new OrderProcessorFixture();
        var items = new List<OrderItem> { new("Laptop", 50000, 2, 1) };
        var request = CreateRequest(items);

        var total = fixture.Processor.ProcessOrder(request);

        Assert.Equal(0, total);
        Assert.Contains(OrderMessages.InsufficientStock("Laptop"), fixture.View.Output);
        Assert.Equal(1, items[0].AvailableStock);
    }

    [Theory]
    [InlineData("SAVE10", 46800.00)]
    [InlineData("SAVE20", 41600.00)]
    [InlineData("WELCOME", 49400.00)]
    [InlineData("UNKNOWN", 52000)]
    [InlineData(null, 52000)]
    public void Applies_the_matching_discount_code(string? discountCode, decimal expectedTotal)
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(CreateSampleItems(), discountCode: discountCode);

        var total = fixture.Processor.ProcessOrder(request);

        Assert.Equal(expectedTotal, total);
    }

    [Fact]
    public void Deducts_ordered_quantities_from_stock_when_inventory_updates_are_enabled()
    {
        var fixture = new OrderProcessorFixture();
        var items = CreateSampleItems();
        var request = CreateRequest(items, shouldUpdateInventory: true);

        fixture.Processor.ProcessOrder(request);

        Assert.Equal(4, items[0].AvailableStock);
        Assert.Equal(8, items[1].AvailableStock);
    }

    [Fact]
    public void Leaves_stock_unchanged_when_inventory_updates_are_disabled()
    {
        var fixture = new OrderProcessorFixture();
        var items = CreateSampleItems();
        var request = CreateRequest(items, shouldUpdateInventory: false);

        fixture.Processor.ProcessOrder(request);

        Assert.Equal(5, items[0].AvailableStock);
        Assert.Equal(10, items[1].AvailableStock);
    }

    [Fact]
    public void Sends_a_confirmation_email_when_requested()
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(CreateSampleItems(), shouldSendConfirmationEmail: true);

        fixture.Processor.ProcessOrder(request);

        Assert.Equal(["rahul@example.com"], fixture.EmailNotifier.SentEmails);
    }

    [Fact]
    public void Skips_the_confirmation_email_when_it_is_not_requested()
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(CreateSampleItems(), shouldSendConfirmationEmail: false);

        fixture.Processor.ProcessOrder(request);

        Assert.Empty(fixture.EmailNotifier.SentEmails);
    }

    [Fact]
    public void Records_successful_orders_in_memory_and_in_the_history_store()
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(CreateSampleItems());

        fixture.Processor.ProcessOrder(request);
        fixture.Processor.ShowOrderHistory();

        Assert.Contains(OrderMessages.HistoryHeader, fixture.View.Output);
        Assert.Contains(
            FixedOrderIdGenerator.OrderId + " - Rahul - " + SampleOrderFinalAmount,
            fixture.View.Output);
        Assert.Equal(
            [FixedOrderIdGenerator.OrderId + ",Rahul,rahul@example.com," + SampleOrderFinalAmount],
            fixture.HistoryStore.Lines);
    }

    [Fact]
    public void Does_not_record_history_when_validation_fails()
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(CreateSampleItems(), customerName: "");

        fixture.Processor.ProcessOrder(request);
        fixture.Processor.ShowOrderHistory();

        Assert.Empty(fixture.HistoryStore.Lines);
        Assert.DoesNotContain("Rahul", fixture.View.Output);
    }

    [Fact]
    public void Accepts_whitespace_only_customer_details_because_the_original_checked_for_empty_strings()
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(
            CreateSampleItems(),
            customerName: " ",
            email: " ",
            address: " ");

        var total = fixture.Processor.ProcessOrder(request);

        Assert.Equal(SampleOrderFinalAmount, total);
    }

    [Fact]
    public void Reports_empty_items_before_a_missing_customer_name()
    {
        var fixture = new OrderProcessorFixture();
        var request = CreateRequest(items: null, customerName: "");

        fixture.Processor.ProcessOrder(request);

        Assert.Contains(OrderMessages.EmptyItems, fixture.View.Output);
        Assert.DoesNotContain(OrderMessages.CustomerNameRequired, fixture.View.Output);
    }

    private static List<OrderItem> CreateSampleItems()
    {
        return
        [
            new OrderItem("Laptop", 50000, 1, 5),
            new OrderItem("Mouse", 1000, 2, 10)
        ];
    }

    private static OrderRequest CreateRequest(
        IReadOnlyList<OrderItem>? items,
        string? customerName = "Rahul",
        string? email = "rahul@example.com",
        string? address = "Patna, Bihar",
        string? paymentMethod = PaymentMethod.Upi,
        string? discountCode = DiscountCatalog.SaveTenPercentCode,
        bool shouldSendConfirmationEmail = true,
        bool shouldUpdateInventory = true)
    {
        return new OrderRequest
        {
            Items = items,
            CustomerName = customerName,
            Email = email,
            Address = address,
            PaymentMethod = paymentMethod,
            DiscountCode = discountCode,
            ShouldSendConfirmationEmail = shouldSendConfirmationEmail,
            ShouldUpdateInventory = shouldUpdateInventory
        };
    }

    private sealed class OrderProcessorFixture
    {
        public OrderProcessorFixture()
        {
            View = new StringOrderView();
            HistoryStore = new InMemoryOrderHistoryStore();
            EmailNotifier = new RecordingEmailNotifier();
            Processor = new OrderProcessor(
                new OrderProcessorDependencies
                {
                    View = View.View,
                    HistoryStore = HistoryStore,
                    EmailNotifier = EmailNotifier,
                    OrderIdGenerator = new FixedOrderIdGenerator(),
                    OrderHistory = new OrderHistory(),
                    Validator = new OrderValidator(),
                    PricingCalculator = new OrderPricingCalculator()
                });
        }

        public StringOrderView View { get; }

        public InMemoryOrderHistoryStore HistoryStore { get; }

        public RecordingEmailNotifier EmailNotifier { get; }

        public OrderProcessor Processor { get; }
    }
}
