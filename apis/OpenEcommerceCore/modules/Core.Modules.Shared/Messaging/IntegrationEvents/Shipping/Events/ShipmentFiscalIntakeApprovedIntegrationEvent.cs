using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;

public record ShipmentFiscalIntakeApprovedIntegrationEvent
{
    public ShipmentFiscalIntakeApprovedDto ShipmentFiscalIntakeApproved { get; init; } = default!;

    public static ShipmentFiscalIntakeApprovedIntegrationEvent CreateEvent(ShipmentFiscalIntakeApprovedDto dto)
    {
        return new ShipmentFiscalIntakeApprovedIntegrationEvent
        {
            ShipmentFiscalIntakeApproved = dto
        };
    }
}
