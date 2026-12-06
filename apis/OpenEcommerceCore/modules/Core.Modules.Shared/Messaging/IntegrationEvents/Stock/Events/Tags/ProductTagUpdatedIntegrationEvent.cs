using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Tags;

public class ProductTagUpdatedIntegrationEvent
{
    public ProductTagItem Tag { get; init; } = default!;

    private ProductTagUpdatedIntegrationEvent()
    {}

    public static ProductTagUpdatedIntegrationEvent CreateEvent(ProductTagItem tag)
    {
        return new ProductTagUpdatedIntegrationEvent
        {
            Tag = tag
        };
    }
}
