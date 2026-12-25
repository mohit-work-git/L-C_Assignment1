using OrderManagement.Domain;

namespace OrderManagement.Application;

public sealed class OrderValidator
{
    public void Validate(OrderRequest request)
    {
        ValidateItemsPresent(request.Items);
        ValidateCustomerDetails(request);
        ValidatePaymentMethod(request.PaymentMethod);
        ValidateItemDetails(request.Items!);
    }

    private static void ValidateItemsPresent(IReadOnlyList<OrderItem>? items)
    {
        if (items is null || items.Count == 0)
        {
            throw new OrderValidationException(OrderMessages.EmptyItems);
        }
    }

    private static void ValidateCustomerDetails(OrderRequest request)
    {
        if (string.IsNullOrEmpty(request.CustomerName))
        {
            throw new OrderValidationException(OrderMessages.CustomerNameRequired);
        }

        if (string.IsNullOrEmpty(request.Email))
        {
            throw new OrderValidationException(OrderMessages.EmailRequired);
        }

        if (string.IsNullOrEmpty(request.Address))
        {
            throw new OrderValidationException(OrderMessages.AddressRequired);
        }
    }

    private static void ValidatePaymentMethod(string? paymentMethod)
    {
        if (!PaymentMethod.IsSupported(paymentMethod))
        {
            throw new OrderValidationException(OrderMessages.InvalidPaymentMethod);
        }
    }

    private static void ValidateItemDetails(IReadOnlyList<OrderItem> items)
    {
        foreach (var item in items)
        {
            if (item.HasInvalidProductDetails())
            {
                throw new OrderValidationException(OrderMessages.InvalidProductDetails);
            }

            if (item.HasInsufficientStock())
            {
                throw new OrderValidationException(OrderMessages.InsufficientStock(item.ProductName));
            }
        }
    }
}
