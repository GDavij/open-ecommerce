using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Services;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Invoicing.Infrastructure.Ocr.LocalTesseract;
using Core.Modules.Invoicing.Infrastructure.Ocr.LocalVision;
using Microsoft.Extensions.Options;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class LocalVisionAndOcrTests
{
    [Fact]
    public void QwenVision_ParseStructuredFiscalJson_ParsesValidPayload()
    {
        var sampleJson = @"
        {
          ""accessKey"": ""35261112345678000195550010000010421008251588"",
          ""issuerTaxId"": ""12.345.678/0001-95"",
          ""recipientTaxId"": ""98.765.432/0001-10"",
          ""totalAmount"": 4998.00,
          ""icmsAmount"": 599.76,
          ""pisAmount"": 82.47,
          ""cofinsAmount"": 379.85,
          ""totalTaxAmount"": 1062.08,
          ""confidenceScore"": 0.992,
          ""documentType"": ""NFe_DANFE""
        }";

        var result = QwenVisionClientAdapter.ParseStructuredFiscalJson(sampleJson, "Qwen2.5-VL-7B");

        result.ShouldNotBeNull();
        result.AccessKey.ShouldBe("35261112345678000195550010000010421008251588");
        result.IssuerTaxId.ShouldBe("12.345.678/0001-95");
        result.TotalAmount.ShouldBe(4998.00m);
        result.IcmsAmount.ShouldBe(599.76m);
        result.PisAmount.ShouldBe(82.47m);
        result.CofinsAmount.ShouldBe(379.85m);
        result.TotalTaxAmount.ShouldBe(1062.08m);
        result.Provider.ShouldBe("QwenVision");
        result.RawMetadata["VlmStructuredJson"].ShouldBe("True");
    }

    [Fact]
    public async Task FiscalOcrIntegrationService_RoutesToQwenVisionAdapter_WhenRequested()
    {
        var qwenVisionMock = Substitute.For<IQwenVisionClientAdapter>();
        var sampleExtracted = new ExtractedFiscalDocument(
            AccessKey: "35261112345678000195550010000010421008251588",
            IssuerTaxId: "12.345.678/0001-95",
            RecipientTaxId: "98.765.432/0001-10",
            TotalAmount: 1850m,
            IcmsAmount: 222m,
            PisAmount: 30m,
            CofinsAmount: 140m,
            TotalTaxAmount: 392m,
            ConfidenceScore: 0.99m,
            DocumentType: "NFe_DANFE",
            Provider: "QwenVision",
            RawMetadata: new System.Collections.Generic.Dictionary<string, string>());

        qwenVisionMock.AnalyzeDocumentTextAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(sampleExtracted);

        var service = new FiscalOcrIntegrationService(
            textractAdapter: null,
            qwenVisionAdapter: qwenVisionMock,
            tesseractAdapter: null);

        var result = await service.ExtractFromOcrAsync("DANFE sample document text", "QwenVision");

        result.ShouldNotBeNull();
        result.Provider.ShouldBe("QwenVision");
        result.AccessKey.ShouldBe("35261112345678000195550010000010421008251588");
        await qwenVisionMock.Received(1).AnalyzeDocumentTextAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public void LocalTesseractAdapter_ReportsInstalled_WhenEnabledAndBinaryExists()
    {
        var binary = Path.GetTempFileName();
        try
        {
            var adapter = new LocalTesseractAdapter(new LocalTesseractOptions { BinaryPath = binary, Enabled = true });

            adapter.IsInstalled.ShouldBeTrue();
        }
        finally
        {
            File.Delete(binary);
        }
    }

    [Fact]
    public void LocalTesseractAdapter_ReportsNotInstalled_WhenBinaryIsMissingOrDisabled()
    {
        var missing = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}");
        var existing = Path.GetTempFileName();
        try
        {
            new LocalTesseractAdapter(new LocalTesseractOptions { BinaryPath = missing, Enabled = true }).IsInstalled.ShouldBeFalse();
            new LocalTesseractAdapter(new LocalTesseractOptions { BinaryPath = existing, Enabled = false }).IsInstalled.ShouldBeFalse();
        }
        finally
        {
            File.Delete(existing);
        }
    }

    [Fact]
    public async Task FiscalOcrIntegrationService_FallsBackToDeterministicParser_WhenLocalServerOffline()
    {
        var qwenVisionMock = Substitute.For<IQwenVisionClientAdapter>();
        qwenVisionMock.AnalyzeDocumentTextAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((ExtractedFiscalDocument?)null);

        var service = new FiscalOcrIntegrationService(
            textractAdapter: null,
            qwenVisionAdapter: qwenVisionMock,
            tesseractAdapter: null);

        var payload = "CHAVE DE ACESSO: 35261112345678000195550010000010421008251588\nVALOR TOTAL: R$ 500,00";
        var result = await service.ExtractFromOcrAsync(payload, "QwenVision");

        result.ShouldNotBeNull();
        result.AccessKey.ShouldBe("35261112345678000195550010000010421008251588");
        result.TotalAmount.ShouldBe(500m);
    }
}
