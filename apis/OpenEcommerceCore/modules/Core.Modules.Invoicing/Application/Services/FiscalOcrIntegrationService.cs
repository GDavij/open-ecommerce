using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract;
using Core.Modules.Invoicing.Infrastructure.Ocr.LocalTesseract;
using Core.Modules.Invoicing.Infrastructure.Ocr.LocalVision;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Modules.Invoicing.Application.Services;

/// <summary>
/// Local fiscal reading. Qwen and Tesseract run only when that provider is requested and answers.
/// AWS Textract is not called. A Textract label is read by the local parser and reported as QaMock.
/// </summary>
public sealed class FiscalOcrIntegrationService : IFiscalOcrIntegrationService
{
    private readonly AwsTextractSchemaParser _schemaParser = new();
    private readonly IAwsTextractClientAdapter? _textractAdapter;
    private readonly IQwenVisionClientAdapter? _qwenVisionAdapter;
    private readonly ILocalTesseractAdapter? _tesseractAdapter;

    [ActivatorUtilitiesConstructor]
    public FiscalOcrIntegrationService(
        IAwsTextractClientAdapter? textractAdapter = null,
        IQwenVisionClientAdapter? qwenVisionAdapter = null,
        ILocalTesseractAdapter? tesseractAdapter = null)
    {
        _textractAdapter = textractAdapter;
        _qwenVisionAdapter = qwenVisionAdapter;
        _tesseractAdapter = tesseractAdapter;
    }

    public FiscalOcrIntegrationService() : this(null, null, null)
    {
    }

    public async Task<ExtractedFiscalDocument> ExtractFromOcrAsync(
        string documentContent,
        string? provider = "QaMock",
        CancellationToken cancellationToken = default)
    {
        var activeProvider = !string.IsNullOrWhiteSpace(provider)
            ? provider.Trim()
            : "QaMock";

        if (IsLocalMockProvider(activeProvider))
            return _schemaParser.Parse(documentContent, "QaMock");

        var isBinaryDoc = IsBase64Document(documentContent, out var documentBytes);

        // 1. Local Vision-LLM (Qwen 2.5-VL / Ollama / LM Studio)
        if (IsQwenVisionProvider(activeProvider) && _qwenVisionAdapter != null)
        {
            if (isBinaryDoc)
            {
                var vlmResult = await _qwenVisionAdapter.AnalyzeImageBytesAsync(documentBytes, "image/png", cancellationToken);
                if (vlmResult != null) return vlmResult;
            }
            else
            {
                var vlmTextResult = await _qwenVisionAdapter.AnalyzeDocumentTextAsync(documentContent, cancellationToken);
                if (vlmTextResult != null) return vlmTextResult;
            }
        }

        // 2. Local Tesseract OCR (Local System Binary)
        if (IsTesseractProvider(activeProvider) && _tesseractAdapter != null && isBinaryDoc)
        {
            var tesseractResult = await _tesseractAdapter.AnalyzeImageBytesAsync(documentBytes, cancellationToken);
            if (tesseractResult != null) return tesseractResult;
        }

        // AWS Textract is outside the local test profile. A Textract label stays on the local parser.
        if (IsAwsTextractProvider(activeProvider))
        {
            _ = _textractAdapter;
            return _schemaParser.Parse(documentContent, "QaMock");
        }

        var extracted = _schemaParser.Parse(documentContent, activeProvider);
        return extracted;
    }

    public Task<ExtractedFiscalDocument> AnalyzeDocumentAsync(
        string documentContent,
        string? provider = null,
        CancellationToken cancellationToken = default)
    {
        return ExtractFromOcrAsync(documentContent, provider, cancellationToken);
    }

    private static bool IsLocalMockProvider(string provider) =>
        provider.Equals("QaMock", StringComparison.OrdinalIgnoreCase)
        || provider.Equals("Auto", StringComparison.OrdinalIgnoreCase);

    private static bool IsQwenVisionProvider(string provider) =>
        provider.Contains("Qwen", StringComparison.OrdinalIgnoreCase) ||
        provider.Contains("Vision", StringComparison.OrdinalIgnoreCase) ||
        provider.Contains("Ollama", StringComparison.OrdinalIgnoreCase) ||
        provider.Contains("LMStudio", StringComparison.OrdinalIgnoreCase);

    private static bool IsTesseractProvider(string provider) =>
        provider.Contains("Tesseract", StringComparison.OrdinalIgnoreCase);

    private static bool IsAwsTextractProvider(string provider) =>
        provider.Contains("Textract", StringComparison.OrdinalIgnoreCase);

    private static bool IsBase64Document(string content, out byte[] bytes)
    {
        bytes = [];
        if (string.IsNullOrWhiteSpace(content)) return false;

        var clean = content.Trim();
        if (clean.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            var commaIndex = clean.IndexOf(',');
            if (commaIndex > 0) clean = clean[(commaIndex + 1)..];
        }

        try
        {
            if (clean.Length % 4 == 0 && (clean.StartsWith("JVBERi0") || clean.StartsWith("/9j/") || clean.StartsWith("iVBORw")))
            {
                bytes = Convert.FromBase64String(clean);
                return bytes.Length > 0;
            }
        }
        catch
        {
            // Not base64
        }

        return false;
    }
}
