namespace Core.Modules.Invoicing.Domain.Contracts.Services;

public record NfseAuthorizationResult(
    bool IsAuthorized,
    string ProtocolNumber,
    int StatusCode,
    string StatusMotivo,
    DateTime AuthorizedAt);

public interface INfseIntegrationService
{
    Task<NfseAuthorizationResult> TransmitServiceInvoiceAsync(
        string serviceDescription,
        decimal amount,
        CancellationToken cancellationToken = default);
}
