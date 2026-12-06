using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Domain.Contracts.Services;

public interface IFiscalDocumentIntelligenceService
{
    Task<ExtractedFiscalDocument> AnalyzeDocumentAsync(
        string documentContent,
        string? provider = null,
        CancellationToken cancellationToken = default);
}
