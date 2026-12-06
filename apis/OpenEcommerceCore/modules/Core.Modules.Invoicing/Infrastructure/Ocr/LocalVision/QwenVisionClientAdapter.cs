using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Domain.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Core.Modules.Invoicing.Infrastructure.Ocr.LocalVision;

public sealed class QwenVisionClientAdapter : IQwenVisionClientAdapter
{
    private readonly HttpClient _httpClient;
    private readonly QwenVisionOptions _options;
    private readonly ILogger<QwenVisionClientAdapter>? _logger;

    private static readonly Regex AccessKeyRegex = new(@"\b\d{44}\b", RegexOptions.Compiled);
    private static readonly Regex CnpjRegex = new(@"\b\d{2}\.?\d{3}\.?\d{3}/?\d{4}-?\d{2}\b", RegexOptions.Compiled);

    private const string SystemPrompt =
        @"You are an expert Brazilian Fiscal Intelligence OCR system specialized in DANFE (Documento Auxiliar da Nota Fiscal Eletronica) and NF-e documents.
Extract all fiscal and tax fields from this document into strict JSON format with exactly these keys:
{
  ""accessKey"": ""44-digit numeric access key (chave de acesso)"",
  ""issuerTaxId"": ""CNPJ of the issuing company (emitente)"",
  ""recipientTaxId"": ""CNPJ or CPF of recipient (destinatario)"",
  ""totalAmount"": 0.00,
  ""icmsAmount"": 0.00,
  ""pisAmount"": 0.00,
  ""cofinsAmount"": 0.00,
  ""totalTaxAmount"": 0.00,
  ""confidenceScore"": 0.98,
  ""documentType"": ""NFe_DANFE""
}
Return ONLY valid JSON without markdown fences, explanation, or conversational text.";

    [ActivatorUtilitiesConstructor]
    public QwenVisionClientAdapter(IServiceProvider serviceProvider)
    {
        var optionsAccessor = (IOptions<QwenVisionOptions>?)serviceProvider.GetService(typeof(IOptions<QwenVisionOptions>));
        _options = optionsAccessor?.Value ?? new QwenVisionOptions();
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds) };
        _logger = (ILogger<QwenVisionClientAdapter>?)serviceProvider.GetService(typeof(ILogger<QwenVisionClientAdapter>));
    }

    public QwenVisionClientAdapter(
        QwenVisionOptions options,
        HttpClient? httpClient = null,
        ILogger<QwenVisionClientAdapter>? logger = null)
    {
        _options = options ?? new QwenVisionOptions();
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds) };
        _logger = logger;
    }

    public QwenVisionClientAdapter() : this(new QwenVisionOptions(), null, null)
    {
    }

    public bool IsConfigured => _options.Enabled && !string.IsNullOrWhiteSpace(_options.EndpointUrl);

    public async Task<bool> IsServerAvailableAsync(CancellationToken cancellationToken = default)
    {
        if (!IsConfigured) return false;

        try
        {
            var baseUri = _options.EndpointUrl.TrimEnd('/');
            // Check Ollama tags or OpenAI models
            var testUri = baseUri.EndsWith("/v1")
                ? $"{baseUri}/models"
                : $"{baseUri}/api/tags";

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(2));
            var response = await _httpClient.GetAsync(testUri, cts.Token);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<ExtractedFiscalDocument?> AnalyzeImageBytesAsync(
        byte[] imageBytes,
        string mimeType = "image/png",
        CancellationToken cancellationToken = default)
    {
        if (!IsConfigured) return null;

        var optimizedBytes = await ImageOcrOptimizer.OptimizeForOcrAsync(imageBytes, cancellationToken);
        var base64 = Convert.ToBase64String(optimizedBytes);
        var baseUri = _options.EndpointUrl.TrimEnd('/');

        try
        {
            if (baseUri.EndsWith("/v1"))
            {
                // OpenAI-compatible Chat Completions (LM Studio, vLLM, LocalAI)
                return await CallOpenAiCompatibleVisionAsync(baseUri, base64, mimeType, cancellationToken);
            }
            else
            {
                // Ollama native API (/api/chat)
                return await CallOllamaVisionAsync(baseUri, base64, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Local Vision OCR provider ({Endpoint}) failed or was unreachable.", _options.EndpointUrl);
            return null;
        }
    }

    public async Task<ExtractedFiscalDocument?> AnalyzeDocumentTextAsync(
        string rawDocumentText,
        CancellationToken cancellationToken = default)
    {
        if (!IsConfigured) return null;

        var baseUri = _options.EndpointUrl.TrimEnd('/');
        var prompt = $"{SystemPrompt}\n\nDocument Text Content:\n{rawDocumentText}";

        try
        {
            if (baseUri.EndsWith("/v1"))
            {
                var payload = new
                {
                    model = _options.ModelName,
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.0
                };

                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{baseUri}/chat/completions", content, cancellationToken);
                if (!response.IsSuccessStatusCode) return null;

                var jsonStr = await response.Content.ReadAsStringAsync(cancellationToken);
                return ParseOpenAiResponse(jsonStr, "LocalVision_OpenAi");
            }
            else
            {
                var payload = new
                {
                    model = _options.ModelName,
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    format = "json",
                    stream = false
                };

                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"{baseUri}/api/chat", content, cancellationToken);
                if (!response.IsSuccessStatusCode) return null;

                var jsonStr = await response.Content.ReadAsStringAsync(cancellationToken);
                return ParseOllamaResponse(jsonStr, "LocalQwenVision_Ollama");
            }
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Local Vision OCR text analysis failed.");
            return null;
        }
    }

    private async Task<ExtractedFiscalDocument?> CallOllamaVisionAsync(
        string baseUri,
        string base64Image,
        CancellationToken cancellationToken)
    {
        var payload = new
        {
            model = _options.ModelName,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = SystemPrompt,
                    images = new[] { base64Image }
                }
            },
            format = "json",
            stream = false
        };

        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{baseUri}/api/chat", content, cancellationToken);
        if (!response.IsSuccessStatusCode) return null;

        var jsonStr = await response.Content.ReadAsStringAsync(cancellationToken);
        return ParseOllamaResponse(jsonStr, "LocalQwenVision_Ollama");
    }

    private async Task<ExtractedFiscalDocument?> CallOpenAiCompatibleVisionAsync(
        string baseUri,
        string base64Image,
        string mimeType,
        CancellationToken cancellationToken)
    {
        var payload = new
        {
            model = _options.ModelName,
            messages = new object[]
            {
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "text", text = SystemPrompt },
                        new
                        {
                            type = "image_url",
                            image_url = new
                            {
                                url = $"data:{mimeType};base64,{base64Image}"
                            }
                        }
                    }
                }
            },
            temperature = 0.0
        };

        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{baseUri}/chat/completions", content, cancellationToken);
        if (!response.IsSuccessStatusCode) return null;

        var jsonStr = await response.Content.ReadAsStringAsync(cancellationToken);
        return ParseOpenAiResponse(jsonStr, "LocalQwenVision_LMStudio");
    }

    private static ExtractedFiscalDocument? ParseOllamaResponse(string jsonStr, string providerEngine)
    {
        using var doc = JsonDocument.Parse(jsonStr);
        if (!doc.RootElement.TryGetProperty("message", out var messageElement)) return null;
        if (!messageElement.TryGetProperty("content", out var contentElement)) return null;

        var text = contentElement.GetString();
        if (string.IsNullOrWhiteSpace(text)) return null;

        return ParseStructuredFiscalJson(text, providerEngine);
    }

    private static ExtractedFiscalDocument? ParseOpenAiResponse(string jsonStr, string providerEngine)
    {
        using var doc = JsonDocument.Parse(jsonStr);
        if (!doc.RootElement.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0) return null;

        var firstChoice = choices[0];
        if (!firstChoice.TryGetProperty("message", out var messageElement)) return null;
        if (!messageElement.TryGetProperty("content", out var contentElement)) return null;

        var text = contentElement.GetString();
        if (string.IsNullOrWhiteSpace(text)) return null;

        return ParseStructuredFiscalJson(text, providerEngine);
    }

    public static ExtractedFiscalDocument? ParseStructuredFiscalJson(string text, string providerEngine)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        var cleanJson = text.Trim();
        if (cleanJson.StartsWith("```"))
        {
            var firstLineBreak = cleanJson.IndexOf('\n');
            if (firstLineBreak > 0) cleanJson = cleanJson[(firstLineBreak + 1)..];
            var endIdx = cleanJson.LastIndexOf("```", StringComparison.Ordinal);
            if (endIdx != -1) cleanJson = cleanJson[..endIdx];
            cleanJson = cleanJson.Trim();
        }

        var startBrace = cleanJson.IndexOf('{');
        var endBrace = cleanJson.LastIndexOf('}');
        if (startBrace >= 0 && endBrace > startBrace)
        {
            cleanJson = cleanJson.Substring(startBrace, endBrace - startBrace + 1);
        }

        cleanJson = Regex.Replace(cleanJson, @"//.*$", "", RegexOptions.Multiline);

        try
        {
            var parseOptions = new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            using var doc = JsonDocument.Parse(cleanJson, parseOptions);
            var root = doc.RootElement;

            var accessKey = root.TryGetProperty("accessKey", out var ak) ? ak.GetString() ?? "" : "";
            var issuerTaxId = root.TryGetProperty("issuerTaxId", out var iti) ? iti.GetString() ?? "" : "";
            var recipientTaxId = root.TryGetProperty("recipientTaxId", out var rti) ? rti.GetString() ?? "" : "";
            var totalAmount = ReadDecimal(root, "totalAmount");
            var icmsAmount = ReadDecimal(root, "icmsAmount");
            var pisAmount = ReadDecimal(root, "pisAmount");
            var cofinsAmount = ReadDecimal(root, "cofinsAmount");
            var totalTaxAmount = ReadDecimal(root, "totalTaxAmount");
            if (totalTaxAmount == 0m) totalTaxAmount = icmsAmount + pisAmount + cofinsAmount;
            var confidence = ReadDecimal(root, "confidenceScore");
            if (confidence == 0m) confidence = 0.985m;

            var metadata = new Dictionary<string, string>
            {
                { "Provider", "QwenVisionLocal" },
                { "Engine", providerEngine },
                { "VlmStructuredJson", "True" },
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
                ConfidenceScore: confidence,
                DocumentType: "NFe_DANFE",
                Provider: "QwenVision",
                RawMetadata: metadata
            );
        }
        catch
        {
            return null;
        }
    }

    private static decimal ReadDecimal(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var prop)) return 0m;
        if (prop.ValueKind == JsonValueKind.Number && prop.TryGetDecimal(out var val)) return val;
        if (prop.ValueKind == JsonValueKind.String)
        {
            var s = prop.GetString()?.Trim().Replace("R$", "").Trim();
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            if (s.Contains(',') && s.Contains('.'))
                s = s.Replace(".", "").Replace(',', '.');
            else if (s.Contains(','))
                s = s.Replace(',', '.');

            if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
                return parsed;
        }
        return 0m;
    }
}
