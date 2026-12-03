using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Application.Services;

/// <summary>
/// Machine-learning and heuristic cross-validation service for Shipper vs Receiver declarations
/// and simulated NF-e generation.
/// </summary>
public sealed class MlFiscalValidationService : IMlFiscalValidationService
{
    private readonly IBrazilianTaxCalculationService _taxCalculationService;
    private readonly INfeAccessKeyGenerator _accessKeyGenerator;

    private static readonly Dictionary<string, string> KnownNcmKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        { "8471.60.52", "keyboard teclado mouse peripheral input digitador" },
        { "8528.52.00", "monitor display tela curvo curved ultrawide oled" },
        { "8471.30.12", "notebook laptop macbook computador portatil" },
        { "8471.70.10", "ssd storage disco drive nvme memory" },
        { "8518.30.00", "headset headphone fone microfone audio" }
    };

    public MlFiscalValidationService(
        IBrazilianTaxCalculationService taxCalculationService,
        INfeAccessKeyGenerator accessKeyGenerator)
    {
        _taxCalculationService = taxCalculationService;
        _accessKeyGenerator = accessKeyGenerator;
    }

    public MlFiscalValidationResult Validate(ShipperDeclaration shipper, ReceiverDeclaration receiver)
    {
        var originUf = (shipper.OriginState ?? "SP").Trim().ToUpperInvariant();
        var destUf = (receiver.DestinationState ?? "SP").Trim().ToUpperInvariant();
        var isInterstate = !string.Equals(originUf, destUf, StringComparison.OrdinalIgnoreCase);

        var flags = new List<string>();
        var recommendations = new List<string>();
        var penalty = 0.0m;

        // 1. CFOP Interstate Harmony Check
        var recommendedCfop = isInterstate
            ? (receiver.IsFinalConsumer ? "6108" : "6102")
            : "5102";

        if (!string.IsNullOrWhiteSpace(shipper.DeclaredCfop))
        {
            var declaredCfop = shipper.DeclaredCfop.Trim();
            if (isInterstate && declaredCfop.StartsWith("5"))
            {
                flags.Add("CfopInterstateConflict");
                recommendations.Add($"Operação interestadual ({originUf} -> {destUf}) exige CFOP iniciado por 6 (Recomendado {recommendedCfop}), mas remetente declarou CFOP interno '{declaredCfop}'.");
                penalty += 0.20m;
            }
            else if (!isInterstate && declaredCfop.StartsWith("6"))
            {
                flags.Add("CfopInternalConflict");
                recommendations.Add($"Operação interna ({originUf} -> {destUf}) exige CFOP 5xxx, mas remetente declarou CFOP interestadual '{declaredCfop}'.");
                penalty += 0.15m;
            }
        }

        // 2. Postal Code (CEP) vs State Jurisdiction Validation
        var destCepClean = Regex.Replace(receiver.DestinationPostalCode ?? "", @"[^\d]", "");
        if (destCepClean.Length >= 5 && int.TryParse(destCepClean[..5], out var cepPrefix))
        {
            var expectedUfFromCep = GetStateFromCepPrefix(cepPrefix);
            if (expectedUfFromCep != null && !string.Equals(expectedUfFromCep, destUf, StringComparison.OrdinalIgnoreCase))
            {
                flags.Add("StatePostalJurisdictionMismatch");
                recommendations.Add($"Inconsistência de jurisdição: CEP '{receiver.DestinationPostalCode}' pertence a {expectedUfFromCep}, porém o destinatário declarou UF '{destUf}'.");
                penalty += 0.25m;
            }
        }

        // 3. Tax ID Format and Length Checks
        var cleanShipperTaxId = Regex.Replace(shipper.ShipperTaxId ?? "", @"[^\d]", "");
        var cleanReceiverTaxId = Regex.Replace(receiver.ReceiverTaxId ?? "", @"[^\d]", "");

        if (cleanShipperTaxId.Length != 14)
        {
            flags.Add("InvalidShipperCnpjLength");
            recommendations.Add("CNPJ do remetente (embarcador) deve conter exatamente 14 dígitos.");
            penalty += 0.20m;
        }

        if (cleanReceiverTaxId.Length is not (11 or 14))
        {
            flags.Add("InvalidReceiverTaxIdLength");
            recommendations.Add("CPF/CNPJ do destinatário deve conter 11 (CPF) ou 14 (CNPJ) dígitos.");
            penalty += 0.20m;
        }

        // 4. Declared Items vs Total Declared Value Check
        var calculatedItemsTotal = shipper.DeclaredItems?.Sum(i => i.Quantity * i.UnitPrice) ?? 0m;
        if (shipper.TotalDeclaredValue > 0 && calculatedItemsTotal > 0 && Math.Abs(calculatedItemsTotal - shipper.TotalDeclaredValue) > 0.05m)
        {
            flags.Add("DeclaredValueDiscrepancy");
            recommendations.Add($"Soma dos itens declarados (R$ {calculatedItemsTotal:F2}) diverge do valor total declarado pelo remetente (R$ {shipper.TotalDeclaredValue:F2}).");
            penalty += 0.15m;
        }

        // 5. NCM Taxonomy Classification Scoring
        var ncmScores = new List<decimal>();
        if (shipper.DeclaredItems != null && shipper.DeclaredItems.Count > 0)
        {
            foreach (var item in shipper.DeclaredItems)
            {
                var cleanNcm = Regex.Replace(item.Ncm ?? "", @"[^\d]", "");
                if (cleanNcm.Length != 8)
                {
                    flags.Add("InvalidNcmLength");
                    recommendations.Add($"Item '{item.ProductName}' possui NCM '{item.Ncm}' inválido (deve ter 8 dígitos).");
                    ncmScores.Add(0.40m);
                    penalty += 0.10m;
                }
                else
                {
                    var isNcmMatched = MatchNcmWithDescription(cleanNcm, item.ProductName);
                    ncmScores.Add(isNcmMatched ? 0.98m : 0.85m);
                }
            }
        }
        else
        {
            ncmScores.Add(0.50m);
            flags.Add("NoDeclaredItems");
            penalty += 0.30m;
        }

        var avgNcmScore = ncmScores.Count > 0 ? ncmScores.Average() : 0.80m;

        // 6. Volumetric Weight Evaluation
        if (shipper.DeclaredGrossWeightKg <= 0)
        {
            flags.Add("MissingGrossWeight");
            recommendations.Add("Peso bruto do manifesto de carga não informado ou zerado.");
            penalty += 0.05m;
        }

        var consistencyScore = Math.Clamp(1.0m - penalty, 0.0m, 1.0m);
        var riskLevel = consistencyScore >= 0.90m
            ? "LowRisk"
            : consistencyScore >= 0.70m
                ? "ModerateReviewRecommended"
                : "HighDiscrepancyRisk";

        if (flags.Count == 0)
        {
            recommendations.Add("Declarações do remetente e destinatário perfeitamente alinhadas com as diretrizes fiscais e tributárias.");
        }

        return new MlFiscalValidationResult(
            IsValid: flags.Count == 0 || consistencyScore >= 0.70m,
            ConsistencyScore: Math.Round(consistencyScore, 4),
            RiskLevel: riskLevel,
            IsInterstate: isInterstate,
            RecommendedCfop: recommendedCfop,
            NcmClassificationScore: Math.Round(avgNcmScore, 2),
            DiscrepancyFlags: flags,
            Recommendations: recommendations,
            EvaluatedAt: DateTime.UtcNow);
    }

    public SimulatedFiscalInvoiceResponse SimulateInvoiceGeneration(ShipperDeclaration shipper, ReceiverDeclaration receiver)
    {
        var validation = Validate(shipper, receiver);

        var totalAmount = shipper.DeclaredItems?.Sum(i => i.Quantity * i.UnitPrice) ?? shipper.TotalDeclaredValue;
        if (totalAmount <= 0) totalAmount = 100m;

        var originUf = (shipper.OriginState ?? "SP").Trim().ToUpperInvariant();
        var destUf = (receiver.DestinationState ?? "SP").Trim().ToUpperInvariant();

        var taxResult = _taxCalculationService.Calculate(originUf, destUf, totalAmount);

        const int series = 1;
        const long simulatedInvoiceNumber = 900142;
        var now = DateTime.UtcNow;

        var accessKey = _accessKeyGenerator.GenerateAccessKey(
            originUf,
            now,
            shipper.ShipperTaxId,
            series,
            simulatedInvoiceNumber);

        var protocolNumber = $"1{GetIbgeCode(originUf)}{now:yyMM}000{simulatedInvoiceNumber}";

        var xmlPayload = $"<nfeProc versao=\"4.00\"><NFe><infNFe Id=\"NFe{accessKey}\"><emit><CNPJ>{shipper.ShipperTaxId}</CNPJ><xNome>{shipper.CompanyName}</xNome><UF>{originUf}</UF></emit><dest><CPF_CNPJ>{receiver.ReceiverTaxId}</CPF_CNPJ><xNome>{receiver.CustomerName}</xNome><UF>{destUf}</UF></dest><total><vNF>{totalAmount:F2}</vNF><vICMS>{taxResult.IcmsAmount:F2}</vICMS></total></infNFe></NFe><protNFe><infProt><nProt>{protocolNumber}</nProt></infProt></protNFe></nfeProc>";
        var xmlDigest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(xmlPayload)));

        return new SimulatedFiscalInvoiceResponse(
            SimulationId: Guid.NewGuid(),
            AccessKey: accessKey,
            SefazMockProtocol: protocolNumber,
            Series: series,
            InvoiceNumber: simulatedInvoiceNumber,
            OriginState: originUf,
            DestinationState: destUf,
            CustomerTaxId: receiver.ReceiverTaxId,
            CustomerName: receiver.CustomerName,
            TotalAmount: totalAmount,
            TotalTaxAmount: taxResult.TotalTaxAmount,
            TaxBreakdown: new TaxBreakdownResponse(
                taxResult.IcmsAmount,
                taxResult.PisAmount,
                taxResult.CofinsAmount,
                taxResult.DifalAmount,
                taxResult.TotalTaxAmount,
                taxResult.EffectiveTaxRate),
            MlValidation: validation,
            SimulatedAt: now,
            XmlDigest: xmlDigest);
    }

    private static string? GetStateFromCepPrefix(int prefix)
    {
        return prefix switch
        {
            >= 1000 and <= 19999 => "SP",
            >= 20000 and <= 28999 => "RJ",
            >= 30000 and <= 39999 => "MG",
            >= 80000 and <= 87999 => "PR",
            >= 90000 and <= 99999 => "RS",
            >= 40000 and <= 48999 => "BA",
            >= 70000 and <= 72799 => "DF",
            _ => null
        };
    }

    private static bool MatchNcmWithDescription(string ncm, string description)
    {
        if (string.IsNullOrWhiteSpace(description)) return true;
        var cleanNcm = ncm.Trim();
        if (KnownNcmKeywords.TryGetValue(cleanNcm, out var keywords))
        {
            var tokens = description.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return tokens.Any(t => keywords.Contains(t, StringComparison.OrdinalIgnoreCase));
        }
        return true;
    }

    private static string GetIbgeCode(string state)
    {
        return state switch
        {
            "SP" => "35",
            "RJ" => "33",
            "MG" => "31",
            "PR" => "41",
            "RS" => "43",
            "BA" => "29",
            _ => "35"
        };
    }
}
