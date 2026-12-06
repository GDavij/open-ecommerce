using Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Events;

public record FiscalInvoiceAuthorizedIntegrationEvent
{
    public FiscalInvoiceAuthorizedDto FiscalInvoiceAuthorized { get; init; } = default!;

    public static FiscalInvoiceAuthorizedIntegrationEvent CreateEvent(FiscalInvoiceAuthorizedDto dto)
    {
        return new FiscalInvoiceAuthorizedIntegrationEvent
        {
            FiscalInvoiceAuthorized = dto
        };
    }
}
