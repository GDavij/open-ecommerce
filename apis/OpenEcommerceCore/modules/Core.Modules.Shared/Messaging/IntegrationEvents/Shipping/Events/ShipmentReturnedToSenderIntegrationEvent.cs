using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;

public record ShipmentReturnedToSenderIntegrationEvent
{
    public ShipmentReturnedToSenderDto ShipmentReturnedToSender { get; init; } = default!;

    public static ShipmentReturnedToSenderIntegrationEvent CreateEvent(ShipmentReturnedToSenderDto dto)
    {
        return new ShipmentReturnedToSenderIntegrationEvent
        {
            ShipmentReturnedToSender = dto
        };
    }
}
