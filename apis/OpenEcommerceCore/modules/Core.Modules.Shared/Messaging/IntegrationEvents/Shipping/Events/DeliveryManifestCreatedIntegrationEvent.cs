using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;

public record DeliveryManifestCreatedIntegrationEvent
{
    public DeliveryManifestCreatedDto DeliveryManifestCreated { get; init; } = default!;

    public static DeliveryManifestCreatedIntegrationEvent CreateEvent(DeliveryManifestCreatedDto dto)
    {
        return new DeliveryManifestCreatedIntegrationEvent
        {
            DeliveryManifestCreated = dto
        };
    }
}
