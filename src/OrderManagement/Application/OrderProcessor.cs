using OrderManagement.Domain;
using OrderManagement.Infrastructure;
using OrderManagement.Presentation;

namespace OrderManagement.Application;

public sealed class OrderProcessor
{
    private readonly IOrderView view;
    private readonly IOrderHistoryStore historyStore;
    private readonly IEmailNotifier emailNotifier;
    private readonly IOrderIdGenerator orderIdGenerator;
    private readonly OrderHistory orderHistory;
    private readonly OrderValidator validator;
    private readonly OrderPricingCalculator pricingCalculator;

    public OrderProcessor(OrderProcessorDependencies dependencies)
    {
        view = dependencies.View;
        historyStore = dependencies.HistoryStore;
        emailNotifier = dependencies.EmailNotifier;
        orderIdGenerator = dependencies.OrderIdGenerator;
        orderHistory = dependencies.OrderHistory;
        validator = dependencies.Validator;
        pricingCalculator = dependencies.PricingCalculator;
    }

    public decimal ProcessOrder(OrderRequest request)
    {
        view.ShowProcessingStarted();

        try
        {
            return ProcessValidatedOrder(request);
        }
        catch (OrderValidationException exception)
        {
            view.ShowError(exception.Message);
            return 0;
        }
    }

    public void ShowOrderHistory()
    {
        view.ShowOrderHistory(orderHistory.GetEntries());
    }

    private decimal ProcessValidatedOrder(OrderRequest request)
    {
        validator.Validate(request);

        var totals = pricingCalculator.Calculate(request.Items!, request.DiscountCode);
        var orderId = orderIdGenerator.Create();

        PresentOrder(request, totals, orderId);
        RecordOrder(orderId, request, totals);
        SendConfirmationIfRequested(request);
        view.ShowProcessingSucceeded();

        return totals.FinalAmount;
    }

    private void PresentOrder(OrderRequest request, OrderTotals totals, string orderId)
    {
        var paymentMethod = PaymentMethod.Parse(request.PaymentMethod!);
        view.ShowPaymentSelected(paymentMethod);
        view.ShowCustomerDetails(request);
        PresentItems(request.Items!);
        UpdateInventoryIfRequested(request);
        view.ShowTotals(totals, orderId);
    }

    private void PresentItems(IReadOnlyList<OrderItem> items)
    {
        foreach (var item in items)
        {
            view.ShowOrderItem(item);
        }
    }

    private void UpdateInventoryIfRequested(OrderRequest request)
    {
        if (!request.ShouldUpdateInventory)
        {
            return;
        }

        foreach (var item in request.Items!)
        {
            item.DeductOrderedQuantityFromStock();
        }
    }

    private void RecordOrder(string orderId, OrderRequest request, OrderTotals totals)
    {
        var record = new OrderHistoryRecord
        {
            OrderId = orderId,
            CustomerName = request.CustomerName,
            Email = request.Email,
            FinalAmount = totals.FinalAmount
        };

        orderHistory.Record(record);
        historyStore.Append(record);
    }

    private void SendConfirmationIfRequested(OrderRequest request)
    {
        if (!request.ShouldSendConfirmationEmail)
        {
            return;
        }

        emailNotifier.SendConfirmation(request.Email);
    }
}
