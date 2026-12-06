using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Product;

public class ProductCreatedIntegrationEvent
{
    public ProductSummary Product { get; init; } = default!;

    private ProductCreatedIntegrationEvent()
    {}

    public static ProductCreatedIntegrationEvent CreateEvent(ProductSummary product)
    {
        return new ProductCreatedIntegrationEvent
        {
            Product = product
        };
    }
}
