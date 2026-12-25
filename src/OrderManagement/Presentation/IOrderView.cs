using OrderManagement.Domain;

namespace OrderManagement.Presentation;

public interface IOrderView
{
    void ShowProcessingStarted();

    void ShowError(string message);

    void ShowPaymentSelected(PaymentMethod paymentMethod);

    void ShowCustomerDetails(OrderRequest request);

    void ShowOrderItem(OrderItem item);

    void ShowTotals(OrderTotals totals, string orderId);

    void ShowProcessingSucceeded();

    void ShowOrderHistory(IReadOnlyList<string> entries);
}
