using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Product;

public class ProductUpdatedIntegrationEvent
{
    public ProductSummary Product { get; init; } = default!;

    private ProductUpdatedIntegrationEvent()
    {}

    public static ProductUpdatedIntegrationEvent CreateEvent(ProductSummary product)
    {
        return new ProductUpdatedIntegrationEvent
        {
            Product = product
        };
    }
}
