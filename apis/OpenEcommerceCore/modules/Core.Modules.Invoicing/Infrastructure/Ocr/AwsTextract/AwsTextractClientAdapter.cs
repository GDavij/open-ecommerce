using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Amazon.Textract;
using Amazon.Textract.Model;
using Core.Modules.Invoicing.Domain.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract;

public sealed class AwsTextractClientAdapter : IAwsTextractClientAdapter
{
    private readonly IAmazonTextract? _client;
    private readonly AwsTextractOptions _options;
    private readonly ILogger<AwsTextractClientAdapter>? _logger;

    private static readonly Regex AccessKeyRegex = new(@"\b\d{44}\b", RegexOptions.Compiled);
    private static readonly Regex CnpjRegex = new(@"\b\d{2}\.?\d{3}\.?\d{3}/?\d{4}-?\d{2}\b", RegexOptions.Compiled);

    public AwsTextractClientAdapter(IServiceProvider serviceProvider)
    {
        var optionsAccessor = (IOptions<AwsTextractOptions>?)serviceProvider.GetService(typeof(IOptions<AwsTextractOptions>));
        _options = optionsAccessor?.Value ?? new AwsTextractOptions();
        _client = (IAmazonTextract?)serviceProvider.GetService(typeof(IAmazonTextract));
        _logger = (ILogger<AwsTextractClientAdapter>?)serviceProvider.GetService(typeof(ILogger<AwsTextractClientAdapter>));
    }

    public AwsTextractClientAdapter(
        AwsTextractOptions options,
        IAmazonTextract? client = null,
        ILogger<AwsTextractClientAdapter>? logger = null)
    {
        _options = options;
        _client = client;
        _logger = logger;
    }

    public bool IsConfigured => _client != null && _options.Enabled;

    public async Task<ExtractedFiscalDocument?> AnalyzeExpenseBytesAsync(
        byte[] documentBytes,
        CancellationToken cancellationToken = default)
    {
        if (!IsConfigured || _client == null)
        {
            _logger?.LogDebug("AWS Textract is not enabled or client not configured. Skipping live OCR call.");
            return null;
        }

        try
        {
            using var memoryStream = new MemoryStream(documentBytes);
            var request = new AnalyzeExpenseRequest
            {
                Document = new Document
                {
                    Bytes = memoryStream
                }
            };

            var response = await _client.AnalyzeExpenseAsync(request, cancellationToken);
            if (response.ExpenseDocuments == null || response.ExpenseDocuments.Count == 0)
            {
                return null;
            }

            var expense = response.ExpenseDocuments[0];
            string accessKey = string.Empty;
            string issuerTaxId = string.Empty;
            string recipientTaxId = string.Empty;
            decimal totalAmount = 0m;
            decimal icmsAmount = 0m;
            decimal pisAmount = 0m;
            decimal cofinsAmount = 0m;
            decimal totalTaxAmount = 0m;
            var confidences = new List<float>();

            foreach (var field in expense.SummaryFields)
            {
                var type = field.Type?.Text?.ToUpperInvariant() ?? string.Empty;
                var label = field.LabelDetection?.Text?.ToUpperInvariant() ?? string.Empty;
                var val = field.ValueDetection?.Text ?? string.Empty;
                var conf = field.ValueDetection?.Confidence ?? field.Type?.Confidence ?? 90f;

                if (type == "INVOICE_RECEIPT_ID" || label.Contains("CHAVE") || label.Contains("ACESSO"))
                {
                    var match = AccessKeyRegex.Match(val);
                    if (match.Success)
                    {
                        accessKey = match.Value;
                        confidences.Add(conf);
                    }
                }
                else if (type == "VENDOR_VAT_NUMBER" || label.Contains("EMITENTE"))
                {
                    var match = CnpjRegex.Match(val);
                    if (match.Success)
                    {
                        issuerTaxId = match.Value;
                        confidences.Add(conf);
                    }
                }
                else if (type == "RECEIVER_VAT_NUMBER" || label.Contains("DESTINATARIO"))
                {
                    var match = CnpjRegex.Match(val);
                    if (match.Success)
                    {
                        recipientTaxId = match.Value;
                        confidences.Add(conf);
                    }
                }
                else if (type == "TOTAL" || label.Contains("VALOR TOTAL"))
                {
                    totalAmount = ParseAmount(val);
                    confidences.Add(conf);
                }
                else if (type == "TAX" || label.Contains("TRIBUTOS"))
                {
                    totalTaxAmount = ParseAmount(val);
                    confidences.Add(conf);
                }
                else if (label.Contains("ICMS"))
                {
                    icmsAmount = ParseAmount(val);
                    confidences.Add(conf);
                }
                else if (label.Contains("PIS"))
                {
                    pisAmount = ParseAmount(val);
                    confidences.Add(conf);
                }
                else if (label.Contains("COFINS"))
                {
                    cofinsAmount = ParseAmount(val);
                    confidences.Add(conf);
                }
            }

            if (totalTaxAmount == 0m && (icmsAmount > 0 || pisAmount > 0 || cofinsAmount > 0))
            {
                totalTaxAmount = icmsAmount + pisAmount + cofinsAmount;
            }

            var avgConfidence = confidences.Count > 0 ? (decimal)(confidences.Average() / 100f) : 0.95m;

            var metadata = new Dictionary<string, string>
            {
                { "Provider", "AwsTextractLiveSdk" },
                { "Parser", "AnalyzeExpenseSdk" },
                { "SummaryFieldsCount", expense.SummaryFields.Count.ToString() },
                { "LineItemGroupsCount", expense.LineItemGroups.Count.ToString() },
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            };

            return new ExtractedFiscalDocument(
                AccessKey: accessKey,
                IssuerTaxId: issuerTaxId,
                RecipientTaxId: recipientTaxId,
                TotalAmount: totalAmount,
                IcmsAmount: icmsAmount,
                PisAmount: pisAmount,
                CofinsAmount: cofinsAmount,
                TotalTaxAmount: totalTaxAmount,
                ConfidenceScore: Math.Round(avgConfidence, 4),
                DocumentType: "NFe_DANFE",
                Provider: "AwsTextract",
                RawMetadata: metadata);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to call live AWS Textract AnalyzeExpenseAsync.");
            return null;
        }
    }

    public async Task<ExtractedFiscalDocument?> AnalyzeDocumentBytesAsync(
        byte[] documentBytes,
        CancellationToken cancellationToken = default)
    {
        if (!IsConfigured || _client == null)
        {
            return null;
        }

        try
        {
            using var memoryStream = new MemoryStream(documentBytes);
            var request = new AnalyzeDocumentRequest
            {
                Document = new Document
                {
                    Bytes = memoryStream
                },
                FeatureTypes = ["FORMS", "TABLES"]
            };

            var response = await _client.AnalyzeDocumentAsync(request, cancellationToken);
            if (response.Blocks == null || response.Blocks.Count == 0)
            {
                return null;
            }

            string accessKey = string.Empty;
            string issuerTaxId = string.Empty;
            string recipientTaxId = string.Empty;
            decimal totalAmount = 0m;
            var confidences = new List<float>();

            foreach (var block in response.Blocks.Where(b => b.BlockType == BlockType.LINE && !string.IsNullOrEmpty(b.Text)))
            {
                var text = block.Text;
                if (string.IsNullOrEmpty(accessKey))
                {
                    var m = AccessKeyRegex.Match(text);
                    if (m.Success)
                    {
                        accessKey = m.Value;
                        confidences.Add(block.Confidence ?? 90f);
                    }
                }

                if (string.IsNullOrEmpty(issuerTaxId))
                {
                    var m = CnpjRegex.Match(text);
                    if (m.Success)
                    {
                        issuerTaxId = m.Value;
                        confidences.Add(block.Confidence ?? 90f);
                    }
                }
            }

            var avgConfidence = confidences.Count > 0 ? (decimal)(confidences.Average() / 100f) : 0.90m;

            var metadata = new Dictionary<string, string>
            {
                { "Provider", "AwsTextractLiveSdk" },
                { "Parser", "AnalyzeDocumentSdk" },
                { "BlocksCount", response.Blocks.Count.ToString() },
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            };

            return new ExtractedFiscalDocument(
                AccessKey: accessKey,
                IssuerTaxId: issuerTaxId,
                RecipientTaxId: recipientTaxId,
                TotalAmount: totalAmount,
                IcmsAmount: 0m,
                PisAmount: 0m,
                CofinsAmount: 0m,
                TotalTaxAmount: 0m,
                ConfidenceScore: Math.Round(avgConfidence, 4),
                DocumentType: "NFe_DANFE",
                Provider: "AwsTextract",
                RawMetadata: metadata);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to call live AWS Textract AnalyzeDocumentAsync.");
            return null;
        }
    }

    private static decimal ParseAmount(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return 0m;
        var clean = raw.Replace("R$", "").Trim();
        if (clean.Contains(','))
        {
            clean = clean.Replace(".", "").Replace(",", ".");
        }
        return decimal.TryParse(clean, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var val) ? val : 0m;
    }
}
