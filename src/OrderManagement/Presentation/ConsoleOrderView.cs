using OrderManagement.Domain;

namespace OrderManagement.Presentation;

public sealed class ConsoleOrderView : IOrderView
{
    private const string SectionDivider = "================================";
    private const string DetailDivider = "--------------------------------";
    private const string ProcessingTitle = "       ORDER PROCESSING";

    private readonly TextWriter output;

    public ConsoleOrderView(TextWriter output)
    {
        this.output = output;
    }

    public void ShowProcessingStarted()
    {
        output.WriteLine(SectionDivider);
        output.WriteLine(ProcessingTitle);
        output.WriteLine(SectionDivider);
    }

    public void ShowError(string message)
    {
        output.WriteLine(message);
    }

    public void ShowPaymentSelected(PaymentMethod paymentMethod)
    {
        output.WriteLine(OrderMessages.PaymentSelected(paymentMethod.Name));
    }

    public void ShowCustomerDetails(OrderRequest request)
    {
        output.WriteLine(DetailDivider);
        output.WriteLine("Customer: " + request.CustomerName);
        output.WriteLine("Email: " + request.Email);
        output.WriteLine("Address: " + request.Address);
        output.WriteLine("Payment: " + request.PaymentMethod);
        output.WriteLine(DetailDivider);
    }

    public void ShowOrderItem(OrderItem item)
    {
        output.WriteLine(
            item.ProductName + " | " +
            item.Quantity + " | " +
            item.UnitPrice + " | " +
            item.LineTotal);
    }

    public void ShowTotals(OrderTotals totals, string orderId)
    {
        output.WriteLine(DetailDivider);
        output.WriteLine("Subtotal: " + totals.Subtotal);
        output.WriteLine("Discount: " + totals.Discount);
        output.WriteLine("Final Amount: " + totals.FinalAmount);
        output.WriteLine("Order ID: " + orderId);
    }

    public void ShowProcessingSucceeded()
    {
        output.WriteLine(OrderMessages.ProcessingSucceeded);
        output.WriteLine(SectionDivider);
    }

    public void ShowOrderHistory(IReadOnlyList<string> entries)
    {
        output.WriteLine(OrderMessages.HistoryHeader);

        foreach (var entry in entries)
        {
            output.WriteLine(entry);
        }
    }
}
