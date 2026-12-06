using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Infrastructure.Ocr.LocalTesseract;

public interface ILocalTesseractAdapter
{
    bool IsInstalled { get; }
    Task<string?> ExtractTextFromImageBytesAsync(byte[] imageBytes, CancellationToken cancellationToken = default);
    Task<ExtractedFiscalDocument?> AnalyzeImageBytesAsync(byte[] imageBytes, CancellationToken cancellationToken = default);
}
