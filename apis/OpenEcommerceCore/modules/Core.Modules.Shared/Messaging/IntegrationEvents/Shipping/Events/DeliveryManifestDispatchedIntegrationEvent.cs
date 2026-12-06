using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;

public record DeliveryManifestDispatchedIntegrationEvent
{
    public DeliveryManifestDispatchedDto DeliveryManifestDispatched { get; init; } = default!;

    public static DeliveryManifestDispatchedIntegrationEvent CreateEvent(DeliveryManifestDispatchedDto dto)
    {
        return new DeliveryManifestDispatchedIntegrationEvent
        {
            DeliveryManifestDispatched = dto
        };
    }
}
