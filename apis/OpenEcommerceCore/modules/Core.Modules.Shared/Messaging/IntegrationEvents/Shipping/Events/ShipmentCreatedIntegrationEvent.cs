using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;

public record ShipmentCreatedIntegrationEvent
{
    public ShipmentCreatedDto ShipmentCreated { get; init; } = default!;

    public static ShipmentCreatedIntegrationEvent CreateEvent(ShipmentCreatedDto shipmentCreated)
    {
        return new ShipmentCreatedIntegrationEvent
        {
            ShipmentCreated = shipmentCreated
        };
    }
}
