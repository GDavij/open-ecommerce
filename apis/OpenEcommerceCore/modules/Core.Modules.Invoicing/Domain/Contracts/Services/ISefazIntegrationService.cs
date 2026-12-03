using Core.Modules.Invoicing.Domain.Entities;

namespace Core.Modules.Invoicing.Domain.Contracts.Services;

public record SefazAuthorizationResult(
    bool IsAuthorized,
    string ProtocolNumber,
    int StatusCode,
    string StatusMotivo,
    DateTime AuthorizedAt
);

public interface ISefazIntegrationService
{
    Task<SefazAuthorizationResult> TransmitInvoiceAsync(FiscalInvoice invoice, CancellationToken cancellationToken = default);
}
