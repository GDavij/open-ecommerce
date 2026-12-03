using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Handlers;
using Core.Modules.Invoicing.Application.Queries;
using Core.Modules.Invoicing.Application.Services;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Enums;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class FiscalAuditTests
{
    private readonly IInvoicingContext _context;
    private readonly IFiscalDocumentIntelligenceService _docAiService;
    private readonly IFiscalDomainService _domainService;
    private readonly INfeAccessKeyGenerator _keyGenerator;
    private readonly IMessageBus _bus;

    public FiscalAuditTests()
    {
        _context = Substitute.For<IInvoicingContext>();
        _docAiService = new FiscalOcrIntegrationService();
        _domainService = new FiscalDomainService();
        _keyGenerator = new NfeAccessKeyGenerator();
        _bus = Substitute.For<IMessageBus>();
    }

    [Fact]
    public async Task AuditFiscalDocument_WhenDocumentMatches_ReconcilesAsVerifiedMatch()
    {
        // Arrange
        var validKey = _keyGenerator.GenerateAccessKey("SP", new DateTime(2026, 11, 1), "12345678000195", 1, 1042);
        var invoice = FiscalInvoice.Create(
            Guid.NewGuid(), 1, 1042,
            validKey,
            "SP", "RJ", "123.456.789-00", "Gabriel Ferreira",
            500m,
            new TaxBreakdown { IcmsTotal = 60m, PisTotal = 8.25m, CofinsTotal = 38m, DifalTotal = 40m, EffectiveRate = 29.25m });

        var invoices = new List<FiscalInvoice> { invoice }.AsQueryable().BuildMockDbSet();
        _context.FiscalInvoices.Returns(invoices);

        var audits = new List<FiscalAudit>().AsQueryable().BuildMockDbSet();
        _context.FiscalAudits.Returns(audits);

        var command = new AuditFiscalDocumentCommand(
            FiscalInvoiceId: invoice.Id,
            DocumentContent: null, // Triggers synthetic perfect match
            ProviderName: "AwsTextract");

        // Act
        var result = await FiscalAuditHandler.Handle(command, _context, _docAiService, _domainService, _keyGenerator, _bus, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Status.ShouldBe(FiscalAuditStatus.VerifiedMatch);
        result.IsReconciled.ShouldBeTrue();
        result.ConfidenceScore.ShouldBeGreaterThan(0.95m);
        result.AccessKeyExtracted.ShouldBe(validKey);

        await _context.FiscalAudits.Received(1).AddAsync(Arg.Any<FiscalAudit>(), Arg.Any<CancellationToken>());
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Any<object>(), Arg.Any<DeliveryOptions?>());
    }

    [Fact]
    public async Task AuditFiscalDocument_WhenAccessKeyCorrupted_FlagsSuspectedFraudOrInvalidKey()
    {
        // Arrange
        var legitimateKey = _keyGenerator.GenerateAccessKey("SP", new DateTime(2026, 11, 1), "12345678000195", 1, 1042);
        var corruptedDigit = ((legitimateKey[43] - '0' + 5) % 10).ToString();
        var corruptedKey = legitimateKey[..43] + corruptedDigit; // Invalid modulo 11 check digit

        var invoice = FiscalInvoice.Create(
            Guid.NewGuid(), 1, 1042,
            legitimateKey,
            "SP", "RJ", "123.456.789-00", "Gabriel Ferreira",
            500m,
            new TaxBreakdown { IcmsTotal = 60m, PisTotal = 8.25m, CofinsTotal = 38m, DifalTotal = 40m, EffectiveRate = 29.25m });

        var invoices = new List<FiscalInvoice> { invoice }.AsQueryable().BuildMockDbSet();
        _context.FiscalInvoices.Returns(invoices);

        var audits = new List<FiscalAudit>().AsQueryable().BuildMockDbSet();
        _context.FiscalAudits.Returns(audits);

        var jsonContent = $"{{\"accessKey\":\"{corruptedKey}\",\"totalAmount\":500,\"icmsAmount\":60,\"pisAmount\":8.25,\"cofinsAmount\":38}}";

        var command = new AuditFiscalDocumentCommand(
            FiscalInvoiceId: invoice.Id,
            DocumentContent: jsonContent,
            ProviderName: "AzureDocumentIntelligence");

        // Act
        var result = await FiscalAuditHandler.Handle(command, _context, _docAiService, _domainService, _keyGenerator, _bus, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(FiscalAuditStatus.SuspectedFraudOrInvalidKey);
        result.IsReconciled.ShouldBeFalse();
        (result.DiscrepancyNotes ?? string.Empty).ShouldContain("Módulo 11");
    }

    [Fact]
    public async Task AuditFiscalDocument_WhenAmountsDiffer_FlagsDiscrepancyDetected()
    {
        // Arrange
        var validKey = _keyGenerator.GenerateAccessKey("SP", new DateTime(2026, 11, 1), "12345678000195", 1, 1042);
        var invoice = FiscalInvoice.Create(
            Guid.NewGuid(), 1, 1042,
            validKey,
            "SP", "RJ", "123.456.789-00", "Gabriel Ferreira",
            500m,
            new TaxBreakdown { IcmsTotal = 60m, PisTotal = 8.25m, CofinsTotal = 38m, DifalTotal = 40m, EffectiveRate = 29.25m });

        var invoices = new List<FiscalInvoice> { invoice }.AsQueryable().BuildMockDbSet();
        _context.FiscalInvoices.Returns(invoices);

        var audits = new List<FiscalAudit>().AsQueryable().BuildMockDbSet();
        _context.FiscalAudits.Returns(audits);

        // Total amount is 750 instead of 500
        var jsonContent = $"{{\"accessKey\":\"{validKey}\",\"totalAmount\":750.00,\"icmsAmount\":60,\"pisAmount\":8.25,\"cofinsAmount\":38}}";

        var command = new AuditFiscalDocumentCommand(
            FiscalInvoiceId: invoice.Id,
            DocumentContent: jsonContent,
            ProviderName: "AwsTextract");

        // Act
        var result = await FiscalAuditHandler.Handle(command, _context, _docAiService, _domainService, _keyGenerator, _bus, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(FiscalAuditStatus.DiscrepancyDetected);
        result.IsReconciled.ShouldBeFalse();
        (result.DiscrepancyNotes ?? string.Empty).ShouldContain("Divergência de valor total");
    }

    [Fact]
    public async Task AnalyzeFiscalDocument_ExtractsFieldsAndValidatesChecksum()
    {
        // Arrange
        var validKey = _keyGenerator.GenerateAccessKey("SP", new DateTime(2026, 11, 1), "12345678000195", 1, 1042);
        var rawDanfe = $"DANFE NOTA FISCAL ELETRONICA CHAVE DE ACESSO: {validKey} VALOR TOTAL: R$ 1.250,00 VALOR ICMS: R$ 225,00";

        var command = new AnalyzeFiscalDocumentCommand(rawDanfe, "AwsTextract");

        // Act
        var result = await FiscalAuditHandler.Handle(command, _docAiService, _domainService, _keyGenerator, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.AccessKey.ShouldBe(validKey);
        result.TotalAmount.ShouldBe(1250m);
        result.IcmsAmount.ShouldBe(225m);
        result.IsAccessKeyChecksumValid.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFiscalInvoiceAudits_ReturnsHistory()
    {
        // Arrange
        var invoiceId = Guid.NewGuid();
        var audit = FiscalAudit.Create(
            invoiceId, "AwsTextract", "NFe_DANFE",
            "35261112345678000195550010000010011008251582",
            500m, 146.25m, 60m, 8.25m, 38m,
            0.99m, FiscalAuditStatus.VerifiedMatch,
            "Reconciled OK", true);

        var audits = new List<FiscalAudit> { audit }.AsQueryable().BuildMockDbSet();
        _context.FiscalAudits.Returns(audits);

        // Act
        var result = await FiscalAuditHandler.Handle(new GetFiscalInvoiceAuditsQuery(invoiceId), _context, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Count.ShouldBe(1);
        result[0].FiscalInvoiceId.ShouldBe(invoiceId);
        result[0].IsReconciled.ShouldBeTrue();
    }
}
