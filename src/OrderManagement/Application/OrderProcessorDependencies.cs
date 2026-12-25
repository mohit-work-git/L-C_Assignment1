using OrderManagement.Domain;
using OrderManagement.Infrastructure;
using OrderManagement.Presentation;

namespace OrderManagement.Application;

public sealed class OrderProcessorDependencies
{
    public required IOrderView View { get; init; }

    public required IOrderHistoryStore HistoryStore { get; init; }

    public required IEmailNotifier EmailNotifier { get; init; }

    public required IOrderIdGenerator OrderIdGenerator { get; init; }

    public required OrderHistory OrderHistory { get; init; }

    public required OrderValidator Validator { get; init; }

    public required OrderPricingCalculator PricingCalculator { get; init; }
}
