using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Domain.Contracts.Services;

public interface IFiscalOcrIntegrationService : IFiscalDocumentIntelligenceService
{
    Task<ExtractedFiscalDocument> ExtractFromOcrAsync(
        string documentContent,
        string? provider = "QaMock",
        CancellationToken cancellationToken = default);
}
