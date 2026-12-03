using Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Events;

public record ShipperReceiverFiscalValidatedIntegrationEvent
{
    public ShipperReceiverFiscalValidatedDto ShipperReceiverValidation { get; init; } = default!;

    public static ShipperReceiverFiscalValidatedIntegrationEvent CreateEvent(ShipperReceiverFiscalValidatedDto dto)
    {
        return new ShipperReceiverFiscalValidatedIntegrationEvent
        {
            ShipperReceiverValidation = dto
        };
    }
}
