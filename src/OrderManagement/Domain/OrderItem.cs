namespace OrderManagement.Domain;

public sealed class OrderItem
{
    public OrderItem(string? productName, decimal unitPrice, int quantity, int availableStock)
    {
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
        AvailableStock = availableStock;
    }

    public string? ProductName { get; }

    public decimal UnitPrice { get; }

    public int Quantity { get; }

    public int AvailableStock { get; private set; }

    public decimal LineTotal => UnitPrice * Quantity;

    public bool HasInvalidProductDetails()
    {
        return Quantity <= 0 || UnitPrice <= 0;
    }

    public bool HasInsufficientStock()
    {
        return Quantity > AvailableStock;
    }

    public void DeductOrderedQuantityFromStock()
    {
        AvailableStock -= Quantity;
    }
}
