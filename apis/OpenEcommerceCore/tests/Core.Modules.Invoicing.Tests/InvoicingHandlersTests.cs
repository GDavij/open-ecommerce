using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Handlers;
using Core.Modules.Invoicing.Application.Queries;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Enums;
using Core.Modules.Invoicing.Domain.Strategies;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class InvoicingHandlersTests
{
    private readonly IInvoicingContext _context;
    private readonly IBrazilianTaxCalculationService _taxService;
    private readonly INfeAccessKeyGenerator _keyGenerator;
    private readonly ISefazIntegrationService _sefazService;
    private readonly IMessageBus _bus;

    public InvoicingHandlersTests()
    {
        _context = Substitute.For<IInvoicingContext>();
        _taxService = Substitute.For<IBrazilianTaxCalculationService>();
        _keyGenerator = Substitute.For<INfeAccessKeyGenerator>();
        _sefazService = Substitute.For<ISefazIntegrationService>();
        _bus = Substitute.For<IMessageBus>();
    }

    [Fact]
    public async Task IssueFiscalInvoice_CalculatesTaxes_GeneratesKey_AndPublishesIntegrationEvent()
    {
        // Arrange
        var invoices = new List<FiscalInvoice>().AsQueryable().BuildMockDbSet();
        _context.FiscalInvoices.Returns(invoices);

        _taxService.Calculate("SP", "RJ", 500m).Returns(new TaxCalculationResult
        {
            IcmsRate = 12m,
            IcmsAmount = 60m,
            PisRate = 1.65m,
            PisAmount = 8.25m,
            CofinsRate = 7.60m,
            CofinsAmount = 38m,
            DifalRate = 8m,
            DifalAmount = 40m,
            EffectiveTaxRate = 29.25m
        });

        _keyGenerator.GenerateAccessKey(Arg.Any<string>(), Arg.Any<DateTime>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<long>())
            .Returns("35261112345678000195550010000010011008251582");

        var command = new IssueFiscalInvoiceCommand(
            OrderId: Guid.NewGuid(),
            OriginState: "SP",
            DestinationState: "RJ",
            CustomerTaxId: "123.456.789-00",
            CustomerName: "Gabriel Ferreira",
            IssuerCnpj: "12.345.678/0001-95",
            Items: new List<IssueFiscalInvoiceItemDto>
            {
                new(Guid.NewGuid(), "Ergonomic Mechanical Keyboard", "8471.60.52", 1, 500m)
            }
        );

        // Act
        var result = await InvoicingHandler.Handle(command, _context, _taxService, _keyGenerator, _bus, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.TotalAmount.ShouldBe(500m);
        result.TotalTaxAmount.ShouldBe(146.25m);
        result.TaxBreakdown.IcmsTotal.ShouldBe(60m);
        result.TaxBreakdown.DifalTotal.ShouldBe(40m);
        result.AccessKey.Length.ShouldBe(44);
        result.Status.ShouldBe(FiscalInvoiceStatus.PendingAuthorization);

        await _context.FiscalInvoices.Received(1).AddAsync(Arg.Any<FiscalInvoice>(), Arg.Any<CancellationToken>());
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Any<object>(), Arg.Any<DeliveryOptions?>());
    }

    [Fact]
    public async Task TransmitFiscalInvoice_WhenAuthorized_UpdatesInvoiceAndPublishesEvent()
    {
        // Arrange
        var invoice = FiscalInvoice.Create(
            Guid.NewGuid(), 1, 1001,
            "35261112345678000195550010000010011008251582",
            "SP", "RJ", "123.456.789-00", "Gabriel Ferreira",
            500m,
            new TaxBreakdown { IcmsTotal = 60m, PisTotal = 8.25m, CofinsTotal = 38m, DifalTotal = 40m, EffectiveRate = 29.25m });

        var invoices = new List<FiscalInvoice> { invoice }.AsQueryable().BuildMockDbSet();
        _context.FiscalInvoices.Returns(invoices);

        _sefazService.TransmitInvoiceAsync(invoice, Arg.Any<CancellationToken>())
            .Returns(new SefazAuthorizationResult(
                IsAuthorized: true,
                ProtocolNumber: "135260098765432",
                StatusCode: 100,
                StatusMotivo: "Autorizado o uso da NF-e",
                AuthorizedAt: DateTime.UtcNow));

        var command = new TransmitFiscalInvoiceCommand(invoice.Id);

        // Act
        var result = await InvoicingHandler.Handle(command, _context, _sefazService, _bus, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(FiscalInvoiceStatus.Authorized);
        result.SefazProtocol.ShouldBe("135260098765432");
        result.AuthorizedAt.ShouldNotBeNull();

        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Any<object>(), Arg.Any<DeliveryOptions?>());
    }

    [Fact]
    public async Task GetFiscalInvoiceById_ReturnsExistingInvoice()
    {
        // Arrange
        var invoice = FiscalInvoice.Create(
            Guid.NewGuid(), 1, 1001,
            "35261112345678000195550010000010011008251582",
            "SP", "SP", "123.456.789-00", "Gabriel Ferreira",
            100m,
            new TaxBreakdown { IcmsTotal = 18m, PisTotal = 1.65m, CofinsTotal = 7.6m, DifalTotal = 0m, EffectiveRate = 27.25m });

        var invoices = new List<FiscalInvoice> { invoice }.AsQueryable().BuildMockDbSet();
        _context.FiscalInvoices.Returns(invoices);

        // Act
        var result = await InvoicingHandler.Handle(new GetFiscalInvoiceByIdQuery(invoice.Id), _context, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(invoice.Id);
        result.TotalAmount.ShouldBe(100m);
    }
}
