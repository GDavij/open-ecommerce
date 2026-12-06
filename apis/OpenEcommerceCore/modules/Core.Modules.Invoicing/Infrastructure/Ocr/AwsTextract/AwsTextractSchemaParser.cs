using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract.Models;

namespace Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract;

public sealed class AwsTextractSchemaParser
{
    private static readonly Regex AccessKeyRegex = new(@"\b\d{44}\b", RegexOptions.Compiled);
    private static readonly Regex CnpjRegex = new(@"\b\d{2}\.?\d{3}\.?\d{3}/?\d{4}-?\d{2}\b", RegexOptions.Compiled);
    private static readonly Regex TotalRegex = new(@"(?:TOTAL|VALOR\s+TOTAL|VNF)[\s:=R$]*([\d\.,]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex IcmsRegex = new(@"(?:ICMS|VALOR\s+ICMS|VICMS)[\s:=R$]*([\d\.,]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex PisRegex = new(@"(?:PIS|VALOR\s+PIS|VPIS)[\s:=R$]*([\d\.,]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex CofinsRegex = new(@"(?:COFINS|VALOR\s+COFINS|VCOFINS)[\s:=R$]*([\d\.,]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public ExtractedFiscalDocument Parse(string rawContent, string provider = "QaMock")
    {
        var trimmed = rawContent?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(trimmed))
        {
            return CreateEmpty(provider);
        }

        if (trimmed.StartsWith("{"))
        {
            if (trimmed.Contains("\"ExpenseDocuments\"") && TryParseExpense(trimmed, provider, out var expenseDoc))
            {
                return expenseDoc;
            }

            if (trimmed.Contains("\"Blocks\"") && TryParseBlocks(trimmed, provider, out var blockDoc))
            {
                return blockDoc;
            }

            if (TryParseGenericJson(trimmed, provider, out var genericDoc))
            {
                return genericDoc;
            }
        }

        return ParseTextFallback(trimmed, provider);
    }

    public bool TryParseExpense(string json, string provider, out ExtractedFiscalDocument document)
    {
        try
        {
            var response = JsonSerializer.Deserialize<TextractExpenseResponse>(json);
            if (response?.ExpenseDocuments == null || response.ExpenseDocuments.Count == 0)
            {
                document = CreateEmpty(provider);
                return false;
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

            var confidences = new List<decimal>();

            foreach (var field in expense.SummaryFields)
            {
                var typeText = field.Type?.Text?.ToUpperInvariant() ?? string.Empty;
                var labelText = field.LabelDetection?.Text?.ToUpperInvariant() ?? string.Empty;
                var valText = field.ValueDetection?.Text ?? string.Empty;
                var confidence = field.ValueDetection?.Confidence ?? field.Type?.Confidence ?? 90m;

                if (typeText == "INVOICE_RECEIPT_ID" || labelText.Contains("CHAVE") || labelText.Contains("ACESSO"))
                {
                    var match = AccessKeyRegex.Match(valText);
                    if (match.Success)
                    {
                        accessKey = match.Value;
                        confidences.Add(confidence);
                    }
                }
                else if (typeText == "VENDOR_VAT_NUMBER" || labelText.Contains("EMITENTE"))
                {
                    var match = CnpjRegex.Match(valText);
                    if (match.Success)
                    {
                        issuerTaxId = match.Value;
                        confidences.Add(confidence);
                    }
                }
                else if (typeText == "RECEIVER_VAT_NUMBER" || labelText.Contains("DESTINATARIO") || labelText.Contains("CLIENTE"))
                {
                    var match = CnpjRegex.Match(valText);
                    if (match.Success)
                    {
                        recipientTaxId = match.Value;
                        confidences.Add(confidence);
                    }
                }
                else if (typeText == "TOTAL" || labelText.Contains("VALOR TOTAL") || labelText.Contains("TOTAL"))
                {
                    totalAmount = ParseDecimalAmount(valText);
                    confidences.Add(confidence);
                }
                else if (typeText == "TAX" || labelText.Contains("TRIBUTOS"))
                {
                    totalTaxAmount = ParseDecimalAmount(valText);
                    confidences.Add(confidence);
                }
                else if (labelText.Contains("ICMS"))
                {
                    icmsAmount = ParseDecimalAmount(valText);
                    confidences.Add(confidence);
                }
                else if (labelText.Contains("PIS"))
                {
                    pisAmount = ParseDecimalAmount(valText);
                    confidences.Add(confidence);
                }
                else if (labelText.Contains("COFINS"))
                {
                    cofinsAmount = ParseDecimalAmount(valText);
                    confidences.Add(confidence);
                }
            }

            // Fallback for access key from blocks if present inside expense
            if (string.IsNullOrEmpty(accessKey) && expense.Blocks != null)
            {
                foreach (var b in expense.Blocks)
                {
                    if (!string.IsNullOrEmpty(b.Text))
                    {
                        var m = AccessKeyRegex.Match(b.Text);
                        if (m.Success)
                        {
                            accessKey = m.Value;
                            confidences.Add(b.Confidence);
                            break;
                        }
                    }
                }
            }

            if (totalTaxAmount == 0m && (icmsAmount > 0 || pisAmount > 0 || cofinsAmount > 0))
            {
                totalTaxAmount = icmsAmount + pisAmount + cofinsAmount;
            }

            var avgConfidence = confidences.Count > 0 ? (confidences.Average() / 100m) : 0.95m;

            var metadata = new Dictionary<string, string>
            {
                { "Provider", provider },
                { "Parser", "AwsTextractExpenseParser" },
                { "SummaryFieldsExtracted", expense.SummaryFields.Count.ToString() },
                { "LineItemGroupsExtracted", expense.LineItemGroups.Count.ToString() },
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            };

            document = new ExtractedFiscalDocument(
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
                Provider: provider,
                RawMetadata: metadata);

            return true;
        }
        catch
        {
            document = CreateEmpty(provider);
            return false;
        }
    }

    public bool TryParseBlocks(string json, string provider, out ExtractedFiscalDocument document)
    {
        try
        {
            var response = JsonSerializer.Deserialize<TextractBlockResponse>(json);
            if (response?.Blocks == null || response.Blocks.Count == 0)
            {
                document = CreateEmpty(provider);
                return false;
            }

            string accessKey = string.Empty;
            string issuerTaxId = string.Empty;
            string recipientTaxId = string.Empty;
            decimal totalAmount = 0m;
            decimal icmsAmount = 0m;
            decimal pisAmount = 0m;
            decimal cofinsAmount = 0m;
            var confidences = new List<decimal>();

            var blocksById = response.Blocks.ToDictionary(b => b.Id, b => b);

            // 1. Check all LINE blocks
            var lines = response.Blocks.Where(b => b.BlockType == "LINE" && !string.IsNullOrEmpty(b.Text)).ToList();
            foreach (var line in lines)
            {
                var text = line.Text!;
                if (string.IsNullOrEmpty(accessKey))
                {
                    var m = AccessKeyRegex.Match(text);
                    if (m.Success)
                    {
                        accessKey = m.Value;
                        confidences.Add(line.Confidence);
                    }
                }

                var cnpjMatches = CnpjRegex.Matches(text);
                if (cnpjMatches.Count > 0 && string.IsNullOrEmpty(issuerTaxId))
                {
                    issuerTaxId = cnpjMatches[0].Value;
                    confidences.Add(line.Confidence);
                    if (cnpjMatches.Count > 1 && string.IsNullOrEmpty(recipientTaxId))
                    {
                        recipientTaxId = cnpjMatches[1].Value;
                    }
                }
                else if (cnpjMatches.Count > 0 && string.IsNullOrEmpty(recipientTaxId))
                {
                    recipientTaxId = cnpjMatches[0].Value;
                    confidences.Add(line.Confidence);
                }

                if (totalAmount == 0m)
                {
                    var totalMatch = TotalRegex.Match(text);
                    if (totalMatch.Success)
                    {
                        totalAmount = ParseAmount(totalMatch);
                        confidences.Add(line.Confidence);
                    }
                }

                if (icmsAmount == 0m)
                {
                    var icmsMatch = IcmsRegex.Match(text);
                    if (icmsMatch.Success) icmsAmount = ParseAmount(icmsMatch);
                }

                if (pisAmount == 0m)
                {
                    var pisMatch = PisRegex.Match(text);
                    if (pisMatch.Success) pisAmount = ParseAmount(pisMatch);
                }

                if (cofinsAmount == 0m)
                {
                    var cofinsMatch = CofinsRegex.Match(text);
                    if (cofinsMatch.Success) cofinsAmount = ParseAmount(cofinsMatch);
                }
            }

            // 2. Resolve KEY_VALUE_SET blocks
            var keyBlocks = response.Blocks.Where(b => b.BlockType == "KEY_VALUE_SET" && b.EntityTypes?.Contains("KEY") == true);
            foreach (var keyBlock in keyBlocks)
            {
                var valRel = keyBlock.Relationships?.FirstOrDefault(r => r.Type == "VALUE");
                if (valRel != null && valRel.Ids.Count > 0 && blocksById.TryGetValue(valRel.Ids[0], out var valBlock))
                {
                    var valText = valBlock.Text ?? string.Empty;
                    if (string.IsNullOrEmpty(accessKey) && AccessKeyRegex.IsMatch(valText))
                    {
                        accessKey = AccessKeyRegex.Match(valText).Value;
                        confidences.Add(valBlock.Confidence);
                    }
                }
            }

            var totalTax = icmsAmount + pisAmount + cofinsAmount;
            var avgConfidence = confidences.Count > 0 ? (confidences.Average() / 100m) : 0.92m;

            var metadata = new Dictionary<string, string>
            {
                { "Provider", provider },
                { "Parser", "AwsTextractBlockParser" },
                { "BlocksCount", response.Blocks.Count.ToString() },
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            };

            document = new ExtractedFiscalDocument(
                AccessKey: accessKey,
                IssuerTaxId: issuerTaxId,
                RecipientTaxId: recipientTaxId,
                TotalAmount: totalAmount,
                IcmsAmount: icmsAmount,
                PisAmount: pisAmount,
                CofinsAmount: cofinsAmount,
                TotalTaxAmount: totalTax,
                ConfidenceScore: Math.Round(avgConfidence, 4),
                DocumentType: "NFe_DANFE",
                Provider: provider,
                RawMetadata: metadata);

            return true;
        }
        catch
        {
            document = CreateEmpty(provider);
            return false;
        }
    }

    private bool TryParseGenericJson(string json, string provider, out ExtractedFiscalDocument document)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var accessKey = GetStringProperty(root, "accessKey", "chaveAcesso", "AccessKey") ?? string.Empty;
            var issuerTaxId = GetStringProperty(root, "issuerTaxId", "cnpjEmitente", "IssuerTaxId") ?? string.Empty;
            var recipientTaxId = GetStringProperty(root, "recipientTaxId", "cnpjDestinatario", "CustomerTaxId") ?? string.Empty;
            var totalAmount = GetDecimalProperty(root, "totalAmount", "valorTotal", "TotalAmount");
            var icms = GetDecimalProperty(root, "icmsAmount", "valorIcms", "IcmsTotal");
            var pis = GetDecimalProperty(root, "pisAmount", "valorPis", "PisTotal");
            var cofins = GetDecimalProperty(root, "cofinsAmount", "valorCofins", "CofinsTotal");
            var confidence = GetDecimalProperty(root, "confidence", "confidenceScore") > 0
                ? GetDecimalProperty(root, "confidence", "confidenceScore")
                : 0.985m;

            var totalTax = icms + pis + cofins;

            var metadata = new Dictionary<string, string>
            {
                { "Provider", provider },
                { "Parser", "GenericJsonParser" },
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            };

            document = new ExtractedFiscalDocument(
                AccessKey: accessKey,
                IssuerTaxId: issuerTaxId,
                RecipientTaxId: recipientTaxId,
                TotalAmount: totalAmount,
                IcmsAmount: icms,
                PisAmount: pis,
                CofinsAmount: cofins,
                TotalTaxAmount: totalTax,
                ConfidenceScore: confidence,
                DocumentType: "NFe_DANFE",
                Provider: provider,
                RawMetadata: metadata);

            return true;
        }
        catch
        {
            document = CreateEmpty(provider);
            return false;
        }
    }

    private ExtractedFiscalDocument ParseTextFallback(string text, string provider)
    {
        var extractedKey = AccessKeyRegex.Match(text).Value;
        var cnpjMatches = CnpjRegex.Matches(text);
        var issuerCnpj = cnpjMatches.Count > 0 ? cnpjMatches[0].Value : string.Empty;
        var recipientCnpj = cnpjMatches.Count > 1 ? cnpjMatches[1].Value : string.Empty;

        var extractedTotal = ParseAmount(TotalRegex.Match(text));
        var extractedIcms = ParseAmount(IcmsRegex.Match(text));
        var extractedPis = ParseAmount(PisRegex.Match(text));
        var extractedCofins = ParseAmount(CofinsRegex.Match(text));

        var calculatedTax = extractedIcms + extractedPis + extractedCofins;
        var confidenceScore = !string.IsNullOrEmpty(extractedKey) && extractedTotal > 0 ? 0.978m : 0.850m;

        var metadata = new Dictionary<string, string>
        {
            { "Provider", provider },
            { "Parser", "TextualOcrHeuristics" },
            { "Timestamp", DateTime.UtcNow.ToString("O") }
        };

        return new ExtractedFiscalDocument(
            AccessKey: extractedKey,
            IssuerTaxId: issuerCnpj,
            RecipientTaxId: recipientCnpj,
            TotalAmount: extractedTotal,
            IcmsAmount: extractedIcms,
            PisAmount: extractedPis,
            CofinsAmount: extractedCofins,
            TotalTaxAmount: calculatedTax,
            ConfidenceScore: confidenceScore,
            DocumentType: "NFe_DANFE",
            Provider: provider,
            RawMetadata: metadata);
    }

    private static ExtractedFiscalDocument CreateEmpty(string provider) =>
        new(
            AccessKey: string.Empty,
            IssuerTaxId: string.Empty,
            RecipientTaxId: string.Empty,
            TotalAmount: 0m,
            IcmsAmount: 0m,
            PisAmount: 0m,
            CofinsAmount: 0m,
            TotalTaxAmount: 0m,
            ConfidenceScore: 0m,
            DocumentType: "NFe_DANFE",
            Provider: provider,
            RawMetadata: new Dictionary<string, string> { { "Provider", provider }, { "Status", "Empty" } });

    private static decimal ParseDecimalAmount(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return 0m;
        var clean = raw.Replace("R$", "").Trim();

        // If it contains comma, it is Brazilian format: "1.250,50" -> "1250.50"
        if (clean.Contains(','))
        {
            clean = clean.Replace(".", "").Replace(",", ".");
        }

        return decimal.TryParse(clean, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : 0m;
    }

    private static decimal ParseAmount(Match match)
    {
        if (!match.Success || match.Groups.Count < 2) return 0m;
        return ParseDecimalAmount(match.Groups[1].Value);
    }

    private static string? GetStringProperty(JsonElement element, params string[] propertyNames)
    {
        foreach (var name in propertyNames)
        {
            if (element.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.String)
                return prop.GetString();
        }
        return null;
    }

    private static decimal GetDecimalProperty(JsonElement element, params string[] propertyNames)
    {
        foreach (var name in propertyNames)
        {
            if (element.TryGetProperty(name, out var prop))
            {
                if (prop.ValueKind == JsonValueKind.Number && prop.TryGetDecimal(out var val))
                    return val;
                if (prop.ValueKind == JsonValueKind.String && decimal.TryParse(prop.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var strVal))
                    return strVal;
            }
        }
        return 0m;
    }
}
