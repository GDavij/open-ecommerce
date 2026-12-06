using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;

public record ShipmentDeliveryFailedIntegrationEvent
{
    public ShipmentDeliveryFailedDto ShipmentDeliveryFailed { get; init; } = default!;

    public static ShipmentDeliveryFailedIntegrationEvent CreateEvent(ShipmentDeliveryFailedDto dto)
    {
        return new ShipmentDeliveryFailedIntegrationEvent
        {
            ShipmentDeliveryFailed = dto
        };
    }
}
