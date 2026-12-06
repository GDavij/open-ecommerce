using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Shared.Qa;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace Core.Modules.Invoicing.Application.Services;

/// <summary>
/// There is no SEFAZ client in this service. QA mode returns a labeled simulation.
/// Every other case stays unauthorized and stores no protocol.
/// </summary>
public sealed class LocalSefazIntegrationService : ISefazIntegrationService
{
    private readonly IHostEnvironment _environment;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LocalSefazIntegrationService(IHostEnvironment environment, IHttpContextAccessor httpContextAccessor)
    {
        _environment = environment;
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<SefazAuthorizationResult> TransmitInvoiceAsync(FiscalInvoice invoice, CancellationToken cancellationToken = default)
    {
        var header = _httpContextAccessor.HttpContext?.Request.Headers[QaMode.HeaderName].ToString();
        if (QaMode.IsEnabled(_environment.EnvironmentName, header))
        {
            return Task.FromResult(new SefazAuthorizationResult(
                IsAuthorized: true,
                ProtocolNumber: QaMode.SimulatedSefazProtocol,
                StatusCode: 0,
                StatusMotivo: "QA mode simulated tpAmb=2 homologation. This did not contact SEFAZ.",
                AuthorizedAt: DateTime.UtcNow));
        }

        return Task.FromResult(new SefazAuthorizationResult(
            IsAuthorized: false,
            ProtocolNumber: string.Empty,
            StatusCode: 0,
            StatusMotivo: "No SEFAZ endpoint is configured.",
            AuthorizedAt: DateTime.UnixEpoch));
    }
}
