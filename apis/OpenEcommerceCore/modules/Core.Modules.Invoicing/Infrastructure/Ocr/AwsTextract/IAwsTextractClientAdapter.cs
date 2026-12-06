using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract;

public interface IAwsTextractClientAdapter
{
    bool IsConfigured { get; }

    Task<ExtractedFiscalDocument?> AnalyzeExpenseBytesAsync(
        byte[] documentBytes,
        CancellationToken cancellationToken = default);

    Task<ExtractedFiscalDocument?> AnalyzeDocumentBytesAsync(
        byte[] documentBytes,
        CancellationToken cancellationToken = default);
}
