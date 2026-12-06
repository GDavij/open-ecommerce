using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Brand;

public class BrandUpdatedIntegrationEvent 
{
    public BrandItem Brand { get; init; } = default!;
    
    private BrandUpdatedIntegrationEvent()
    {}

    public static BrandUpdatedIntegrationEvent CreateEvent(BrandItem brand)
    {
        return new BrandUpdatedIntegrationEvent
        {
            Brand = brand
        };
    }
}
