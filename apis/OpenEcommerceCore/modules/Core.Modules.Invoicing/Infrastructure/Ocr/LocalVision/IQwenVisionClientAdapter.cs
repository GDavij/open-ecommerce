using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Infrastructure.Ocr.LocalVision;

public interface IQwenVisionClientAdapter
{
    bool IsConfigured { get; }
    Task<bool> IsServerAvailableAsync(CancellationToken cancellationToken = default);
    Task<ExtractedFiscalDocument?> AnalyzeImageBytesAsync(
        byte[] imageBytes,
        string mimeType = "image/png",
        CancellationToken cancellationToken = default);
    Task<ExtractedFiscalDocument?> AnalyzeDocumentTextAsync(
        string rawDocumentText,
        CancellationToken cancellationToken = default);
}
