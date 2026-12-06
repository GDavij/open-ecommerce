using System.Text.RegularExpressions;
using Core.Modules.Invoicing.Domain.Contracts.Services;

namespace Core.Modules.Invoicing.Application.Services;

/// <summary>
/// Generates the standard 44-digit NF-e access key (Chave de Acesso) with Modulo 11 check digit.
/// </summary>
public sealed class NfeAccessKeyGenerator : INfeAccessKeyGenerator
{
    private static readonly Dictionary<string, string> StateIbgeCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        { "RO", "11" }, { "AC", "12" }, { "AM", "13" }, { "RR", "14" },
        { "PA", "15" }, { "AP", "16" }, { "TO", "17" }, { "MA", "21" },
        { "PI", "22" }, { "CE", "23" }, { "RN", "24" }, { "PB", "25" },
        { "PE", "26" }, { "AL", "27" }, { "SE", "28" }, { "BA", "29" },
        { "MG", "31" }, { "ES", "32" }, { "RJ", "33" }, { "SP", "35" },
        { "PR", "41" }, { "SC", "42" }, { "RS", "43" }, { "MS", "50" },
        { "MT", "51" }, { "GO", "52" }, { "DF", "53" }
    };

    public string GenerateAccessKey(string state, DateTime issuedAt, string issuerCnpj, int series, long invoiceNumber)
    {
        var cleanState = state.Trim().ToUpperInvariant();
        var cUf = StateIbgeCodes.TryGetValue(cleanState, out var code) ? code : "35";
        var aamm = issuedAt.ToString("yyMM");
        var cleanCnpj = Regex.Replace(issuerCnpj, @"[^\d]", string.Empty).PadLeft(14, '0');
        if (cleanCnpj.Length > 14) cleanCnpj = cleanCnpj[^14..];

        const string mod = "55"; // NF-e model 55
        var serie = Math.Clamp(series, 1, 999).ToString("D3");
        var nNf = (invoiceNumber % 1_000_000_000).ToString("D9");
        const string tpEmis = "1"; // Normal emission
        var cNf = ((invoiceNumber * 7919) % 100_000_000).ToString("D8"); // Deterministic pseudo-random 8-digit code

        var rawKey = $"{cUf}{aamm}{cleanCnpj}{mod}{serie}{nNf}{tpEmis}{cNf}";
        var checkDigit = CalculateCheckDigit(rawKey);

        return $"{rawKey}{checkDigit}";
    }

    public int CalculateCheckDigit(string keyWithoutCheckDigit)
    {
        var sum = 0;
        var weight = 2;

        for (var i = keyWithoutCheckDigit.Length - 1; i >= 0; i--)
        {
            var digit = keyWithoutCheckDigit[i] - '0';
            sum += digit * weight;
            weight = weight == 9 ? 2 : weight + 1;
        }

        var remainder = sum % 11;
        return remainder is 0 or 1 ? 0 : 11 - remainder;
    }
}
