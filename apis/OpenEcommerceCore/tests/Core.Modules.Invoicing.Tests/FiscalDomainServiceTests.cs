using System;
using System.Collections.Generic;
using Core.Modules.Invoicing.Application.Services;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Enums;
using Core.Modules.Invoicing.Domain.Models;
using Shouldly;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class FiscalDomainServiceTests
{
    private readonly FiscalDomainService _service = new();
    private readonly NfeAccessKeyGenerator _keyGenerator = new();

    [Fact]
    public void VerifyAccessKeyChecksum_WhenKeyHasValidModulo11_ReturnsTrue()
    {
        // Arrange
        var validKey = _keyGenerator.GenerateAccessKey("SP", new DateTime(2026, 11, 4), "12345678000195", 1, 900142);

        // Act
        var result = _service.VerifyAccessKeyChecksum(validKey);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void VerifyAccessKeyChecksum_WhenCheckDigitIsCorrupted_ReturnsFalse()
    {
        // Arrange
        var validKey = _keyGenerator.GenerateAccessKey("SP", new DateTime(2026, 11, 4), "12345678000195", 1, 900142);
        var corruptedDigit = ((validKey[43] - '0' + 1) % 10).ToString();
        var corruptedKey = validKey[..43] + corruptedDigit;

        // Act
        var result = _service.VerifyAccessKeyChecksum(corruptedKey);

        // Assert
        result.ShouldBeFalse();
    }

    [Theory]
    [InlineData("12.345.678/0001-95", true)]
    [InlineData("11.222.333/0001-44", false)] // Invalid check digit
    [InlineData("00.000.000/0000-00", false)] // Trivial sequence
    public void VerifyTaxId_ValidatesCnpjCheckDigits(string cnpj, bool expected)
    {
        // Act
        var result = _service.VerifyTaxId(cnpj);

        // Assert
        result.ShouldBe(expected);
    }

    [Fact]
    public void VerifyTaxHarmony_WhenTaxesBalanceWithinTolerance_ReturnsTrue()
    {
        // 120 + 16.5 + 76 = 212.50
        var result = _service.VerifyTaxHarmony(120m, 16.5m, 76m, 212.50m);
        result.ShouldBeTrue();
    }

    [Fact]
    public void VerifyTaxHarmony_WhenTaxesDiverge_ReturnsFalse()
    {
        // 120 + 16.5 + 76 = 212.50 vs 250.00
        var result = _service.VerifyTaxHarmony(120m, 16.5m, 76m, 250.00m);
        result.ShouldBeFalse();
    }

    [Fact]
    public void ValidateDocument_WhenDocumentMatchesInternalInvoice_ReconcilesSuccessfully()
    {
        // Arrange
        var key = _keyGenerator.GenerateAccessKey("SP", new DateTime(2026, 11, 4), "12345678000195", 1, 1042);
        var invoice = FiscalInvoice.Create(
            Guid.NewGuid(), 1, 1042, key,
            "SP", "RJ", "98.765.432/0001-10", "Rio Retailer S.A.",
            5000m,
            new TaxBreakdown { IcmsTotal = 600m, PisTotal = 82.5m, CofinsTotal = 380m, DifalTotal = 300m, EffectiveRate = 27.25m });

        var extracted = new ExtractedFiscalDocument(
            AccessKey: key,
            IssuerTaxId: "12.345.678/0001-95",
            RecipientTaxId: "98.765.432/0001-10",
            TotalAmount: 5000m,
            IcmsAmount: 600m,
            PisAmount: 82.5m,
            CofinsAmount: 380m,
            TotalTaxAmount: 1062.5m,
            ConfidenceScore: 0.99m,
            DocumentType: "NFe_DANFE",
            Provider: "AwsTextract",
            RawMetadata: new Dictionary<string, string>());

        // Act
        var result = _service.ValidateDocument(extracted, invoice);

        // Assert
        result.IsValid.ShouldBeTrue();
        result.Status.ShouldBe(FiscalAuditStatus.VerifiedMatch);
        result.Rules.Count.ShouldBeGreaterThanOrEqualTo(4);
        result.Rules.ShouldAllBe(r => r.Passed);
    }
}
