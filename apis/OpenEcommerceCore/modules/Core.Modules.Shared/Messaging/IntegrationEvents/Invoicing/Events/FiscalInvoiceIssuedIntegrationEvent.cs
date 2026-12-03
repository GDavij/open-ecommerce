using Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Events;

public record FiscalInvoiceIssuedIntegrationEvent
{
    public FiscalInvoiceIssuedDto FiscalInvoiceIssued { get; init; } = default!;

    public static FiscalInvoiceIssuedIntegrationEvent CreateEvent(FiscalInvoiceIssuedDto dto)
    {
        return new FiscalInvoiceIssuedIntegrationEvent
        {
            FiscalInvoiceIssued = dto
        };
    }
}
