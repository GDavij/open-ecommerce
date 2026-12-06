using Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Events;

public record FiscalDocumentAuditedIntegrationEvent
{
    public FiscalDocumentAuditedDto FiscalDocumentAudited { get; init; } = default!;

    public static FiscalDocumentAuditedIntegrationEvent CreateEvent(FiscalDocumentAuditedDto dto)
    {
        return new FiscalDocumentAuditedIntegrationEvent
        {
            FiscalDocumentAudited = dto
        };
    }
}
