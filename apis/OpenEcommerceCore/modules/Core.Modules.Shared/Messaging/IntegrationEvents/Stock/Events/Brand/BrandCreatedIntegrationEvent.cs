using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Brand;

public class BrandCreatedIntegrationEvent 
{
    public BrandItem Brand { get; init; } = default!;
    
    private BrandCreatedIntegrationEvent()
    {}

    public static BrandCreatedIntegrationEvent CreateEvent(BrandItem brand)
    {
        return new BrandCreatedIntegrationEvent
        {
            Brand = brand
        };
    }
}
