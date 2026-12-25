namespace OrderManagement.Domain;

public static class OrderMessages
{
    public const string EmptyItems = "Order items cannot be empty.";
    public const string CustomerNameRequired = "Customer name is required.";
    public const string EmailRequired = "Email is required.";
    public const string AddressRequired = "Address is required.";
    public const string InvalidPaymentMethod = "Invalid payment method.";
    public const string InvalidProductDetails = "Invalid product details.";
    public const string ProcessingSucceeded = "Order processed successfully.";
    public const string HistoryHeader = "ORDER HISTORY";
    public const string EmailSent = "Email sent successfully.";

    public static string InsufficientStock(string? productName)
    {
        return $"Insufficient stock for {productName}";
    }

    public static string SendingConfirmationEmail(string? email)
    {
        return "Sending confirmation email to " + email;
    }

    public static string PaymentSelected(string paymentMethodName)
    {
        return paymentMethodName + " payment selected.";
    }
}
