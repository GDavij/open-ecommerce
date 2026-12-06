using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Tags;

public class ProductTagCreatedIntegrationEvent
{
    public ProductTagItem Tag { get; init; } = default!;

    private ProductTagCreatedIntegrationEvent()
    {}

    public static ProductTagCreatedIntegrationEvent CreateEvent(ProductTagItem tag)
    {
        return new ProductTagCreatedIntegrationEvent
        {
            Tag = tag
        };
    }
}
