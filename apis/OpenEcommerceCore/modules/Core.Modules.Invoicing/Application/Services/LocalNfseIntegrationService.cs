using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Shared.Qa;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace Core.Modules.Invoicing.Application.Services;

/// <summary>
/// Local NFS-e adapter. QA mode returns a labeled protocol.
/// Every other case stays unauthorized. This type does not open a socket.
/// </summary>
public sealed class LocalNfseIntegrationService : INfseIntegrationService
{
    private readonly IHostEnvironment _environment;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LocalNfseIntegrationService(IHostEnvironment environment, IHttpContextAccessor httpContextAccessor)
    {
        _environment = environment;
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<NfseAuthorizationResult> TransmitServiceInvoiceAsync(
        string serviceDescription,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(serviceDescription))
            throw new ArgumentException("Service description is required.", nameof(serviceDescription));
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Service amount cannot be negative.");

        var header = _httpContextAccessor.HttpContext?.Request.Headers[QaMode.HeaderName].ToString();
        if (QaMode.IsEnabled(_environment.EnvironmentName, header))
        {
            return Task.FromResult(new NfseAuthorizationResult(
                IsAuthorized: true,
                ProtocolNumber: QaMode.SimulatedNfseProtocol,
                StatusCode: 0,
                StatusMotivo: "QA mode simulated NFS-e nacional. This did not contact SEFIN.",
                AuthorizedAt: DateTime.UtcNow));
        }

        return Task.FromResult(new NfseAuthorizationResult(
            IsAuthorized: false,
            ProtocolNumber: string.Empty,
            StatusCode: 0,
            StatusMotivo: "No NFS-e endpoint is configured.",
            AuthorizedAt: DateTime.UnixEpoch));
    }
}
