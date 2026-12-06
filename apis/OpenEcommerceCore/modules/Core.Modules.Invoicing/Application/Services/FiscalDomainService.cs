using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Enums;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Application.Services;

public sealed class FiscalDomainService : IFiscalDomainService
{
    private static readonly Regex DigitsOnly = new(@"\D", RegexOptions.Compiled);

    public FiscalValidationResult ValidateDocument(
        ExtractedFiscalDocument extracted,
        FiscalInvoice? existingInvoice = null)
    {
        var rules = new List<FiscalValidationRuleReport>();

        // 1. RULE-SEFAZ-001: Access Key Checksum (Modulo 11)
        var keyDigits = DigitsOnly.Replace(extracted.AccessKey ?? string.Empty, "");
        if (string.IsNullOrEmpty(keyDigits))
        {
            rules.Add(new FiscalValidationRuleReport(
                "RULE-SEFAZ-001",
                "SEFAZ Modulo 11 Access Key Verification",
                FiscalRuleSeverity.Error,
                false,
                "Chave de acesso NF-e ausente ou ilegível na extração OCR."));
        }
        else if (keyDigits.Length != 44)
        {
            rules.Add(new FiscalValidationRuleReport(
                "RULE-SEFAZ-001",
                "SEFAZ Modulo 11 Access Key Verification",
                FiscalRuleSeverity.Error,
                false,
                $"Chave de acesso deve conter exatamente 44 dígitos numéricos (encontrados: {keyDigits.Length})."));
        }
        else
        {
            var isValidKey = VerifyAccessKeyChecksum(keyDigits);
            rules.Add(new FiscalValidationRuleReport(
                "RULE-SEFAZ-001",
                "SEFAZ Modulo 11 Access Key Verification",
                isValidKey ? FiscalRuleSeverity.Information : FiscalRuleSeverity.Error,
                isValidKey,
                isValidKey
                    ? "Dígito verificador (DV) da Chave de Acesso NF-e autêntico conforme SEFAZ Módulo 11."
                    : "Dígito verificador inválido na Chave de Acesso NF-e (falha no cálculo Módulo 11)."));
        }

        // 2. RULE-CNPJ-002: Tax ID (CNPJ/CPF) Validation
        var issuerDigits = DigitsOnly.Replace(extracted.IssuerTaxId ?? string.Empty, "");
        if (string.IsNullOrEmpty(issuerDigits))
        {
            rules.Add(new FiscalValidationRuleReport(
                "RULE-CNPJ-002",
                "Brazilian Tax ID Algorithm Check",
                FiscalRuleSeverity.Information,
                true,
                "CNPJ do Emitente não fornecido no trecho extraído."));
        }
        else
        {
            var isIssuerValid = VerifyTaxId(issuerDigits);
            rules.Add(new FiscalValidationRuleReport(
                "RULE-CNPJ-002",
                "Brazilian Tax ID Algorithm Check",
                isIssuerValid ? FiscalRuleSeverity.Information : FiscalRuleSeverity.Error,
                isIssuerValid,
                isIssuerValid
                    ? $"CNPJ do emitente ({extracted.IssuerTaxId}) é matematicamente válido na Receita Federal."
                    : $"CNPJ do emitente ({extracted.IssuerTaxId}) possui dígitos verificadores matematicamente inválidos."));
        }

        // 3. RULE-TAX-003: Tax Breakdown Harmony
        var isTaxHarmonious = VerifyTaxHarmony(
            extracted.IcmsAmount,
            extracted.PisAmount,
            extracted.CofinsAmount,
            extracted.TotalTaxAmount);

        rules.Add(new FiscalValidationRuleReport(
            "RULE-TAX-003",
            "Brazilian Fiscal Tax Arithmetic Balance",
            isTaxHarmonious ? FiscalRuleSeverity.Information : FiscalRuleSeverity.Error,
            isTaxHarmonious,
            isTaxHarmonious
                ? $"Tributos consolidados (ICMS R$ {extracted.IcmsAmount:F2} + PIS R$ {extracted.PisAmount:F2} + COFINS R$ {extracted.CofinsAmount:F2}) totalizam R$ {extracted.TotalTaxAmount:F2} harmonicamente."
                : $"Divergência aritmética nos tributos: soma dos itens (R$ {(extracted.IcmsAmount + extracted.PisAmount + extracted.CofinsAmount):F2}) difere do total informado (R$ {extracted.TotalTaxAmount:F2})."));

        // 4. RULE-CONF-005: OCR Extraction Confidence Gate
        var hasSufficientConfidence = extracted.ConfidenceScore >= 0.85m;
        rules.Add(new FiscalValidationRuleReport(
            "RULE-CONF-005",
            "OCR Extraction Confidence Score",
            hasSufficientConfidence ? FiscalRuleSeverity.Information : FiscalRuleSeverity.Warning,
            hasSufficientConfidence,
            hasSufficientConfidence
                ? $"Índice de confiança da extração Textract satisfatório ({(extracted.ConfidenceScore * 100):F1}%)."
                : $"Atenção: Confiança de extração Textract limítrofe ({(extracted.ConfidenceScore * 100):F1}%). Recomenda-se conferência manual."));

        // 5. RULE-RECON-006: System Reconciliation (If comparing against an existing invoice)
        if (existingInvoice != null)
        {
            var keyMatch = string.Equals(
                DigitsOnly.Replace(existingInvoice.AccessKey, ""),
                keyDigits,
                StringComparison.OrdinalIgnoreCase);

            var amountDiff = Math.Abs(existingInvoice.TotalAmount - extracted.TotalAmount);
            var amountMatch = amountDiff <= 0.05m;

            var reconPassed = keyMatch && amountMatch;

            string reconDetails;
            if (reconPassed)
            {
                reconDetails = $"Documento fiscal 100% conciliado com a NF-e #{existingInvoice.InvoiceNumber} registrada no banco.";
            }
            else if (!keyMatch)
            {
                reconDetails = $"Divergência de chave: Documento '{extracted.AccessKey}' vs SEFAZ '{existingInvoice.AccessKey}'.";
            }
            else
            {
                reconDetails = $"Divergência de valor total: Extraído R${extracted.TotalAmount:F2} vs SEFAZ R${existingInvoice.TotalAmount:F2} (Delta R${amountDiff:F2}).";
            }

            rules.Add(new FiscalValidationRuleReport(
                "RULE-RECON-006",
                "Internal Ledger Reconciliation Cross-Check",
                reconPassed ? FiscalRuleSeverity.Information : FiscalRuleSeverity.Error,
                reconPassed,
                reconDetails));
        }

        var anyErrors = rules.Any(r => r.Severity == FiscalRuleSeverity.Error && !r.Passed);
        var anyWarnings = rules.Any(r => r.Severity == FiscalRuleSeverity.Warning && !r.Passed);

        FiscalAuditStatus status;
        var keyFailed = rules.Any(r => r.RuleCode == "RULE-SEFAZ-001" && !r.Passed);
        if (keyFailed)
        {
            status = FiscalAuditStatus.SuspectedFraudOrInvalidKey;
        }
        else if (anyErrors || anyWarnings)
        {
            status = FiscalAuditStatus.DiscrepancyDetected;
        }
        else
        {
            status = FiscalAuditStatus.VerifiedMatch;
        }

        var notes = string.Join("; ", rules.Where(r => !r.Passed).Select(r => r.Details));
        if (string.IsNullOrEmpty(notes))
        {
            notes = "Documento fiscal DANFE aprovado integralmente em todas as regras de negócio SEFAZ.";
        }

        return new FiscalValidationResult(
            IsValid: !anyErrors,
            Status: status,
            CompositeConfidence: extracted.ConfidenceScore,
            SummaryNotes: notes,
            Rules: rules);
    }

    public bool VerifyAccessKeyChecksum(string accessKey)
    {
        var clean = DigitsOnly.Replace(accessKey, "");
        if (clean.Length != 44) return false;

        var baseKey = clean[..43];
        var expectedDv = int.Parse(clean[43..44]);

        int sum = 0;
        int weight = 2;

        for (int i = baseKey.Length - 1; i >= 0; i--)
        {
            sum += (baseKey[i] - '0') * weight;
            weight++;
            if (weight > 9) weight = 2;
        }

        var remainder = sum % 11;
        var calculatedDv = remainder < 2 ? 0 : 11 - remainder;

        return calculatedDv == expectedDv;
    }

    public bool VerifyTaxId(string taxId)
    {
        var clean = DigitsOnly.Replace(taxId, "");
        return clean.Length switch
        {
            14 => VerifyCnpj(clean),
            11 => VerifyCpf(clean),
            _ => false
        };
    }

    public bool VerifyTaxHarmony(decimal icms, decimal pis, decimal cofins, decimal totalTax, decimal tolerance = 0.05m)
    {
        var sum = icms + pis + cofins;
        return Math.Abs(sum - totalTax) <= tolerance;
    }

    private static bool VerifyCnpj(string cnpj)
    {
        if (cnpj.Distinct().Count() == 1) return false;

        int[] multiplier1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] multiplier2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var tempCnpj = cnpj[..12];
        int sum = 0;

        for (int i = 0; i < 12; i++)
            sum += (tempCnpj[i] - '0') * multiplier1[i];

        int remainder = sum % 11;
        int digit1 = remainder < 2 ? 0 : 11 - remainder;

        tempCnpj += digit1;
        sum = 0;
        for (int i = 0; i < 13; i++)
            sum += (tempCnpj[i] - '0') * multiplier2[i];

        remainder = sum % 11;
        int digit2 = remainder < 2 ? 0 : 11 - remainder;

        return cnpj.EndsWith($"{digit1}{digit2}");
    }

    private static bool VerifyCpf(string cpf)
    {
        if (cpf.Distinct().Count() == 1) return false;

        int[] multiplier1 = [10, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] multiplier2 = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];

        var tempCpf = cpf[..9];
        int sum = 0;

        for (int i = 0; i < 9; i++)
            sum += (tempCpf[i] - '0') * multiplier1[i];

        int remainder = sum % 11;
        int digit1 = remainder < 2 ? 0 : 11 - remainder;

        tempCpf += digit1;
        sum = 0;
        for (int i = 0; i < 10; i++)
            sum += (tempCpf[i] - '0') * multiplier2[i];

        remainder = sum % 11;
        int digit2 = remainder < 2 ? 0 : 11 - remainder;

        return cpf.EndsWith($"{digit1}{digit2}");
    }
}
