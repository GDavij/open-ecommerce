using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;

public record ShipmentDeliveredIntegrationEvent
{
    public ShipmentDeliveredDto ShipmentDelivered { get; init; } = default!;

    public static ShipmentDeliveredIntegrationEvent CreateEvent(ShipmentDeliveredDto shipmentDelivered)
    {
        return new ShipmentDeliveredIntegrationEvent
        {
            ShipmentDelivered = shipmentDelivered
        };
    }
}
