using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Handlers;
using Core.Modules.Invoicing.Application.Services;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Invoicing.Domain.Strategies;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class MlFiscalValidationTests
{
    private readonly MlFiscalValidationService _service;
    private readonly IInvoicingContext _context;
    private readonly IMessageBus _bus;

    public MlFiscalValidationTests()
    {
        var strategies = new IBrazilianStateTaxStrategy[]
        {
            new SaoPauloStateTaxStrategy(),
            new RioDeJaneiroStateTaxStrategy(),
            new DefaultBrazilianStateTaxStrategy()
        };
        var taxService = new BrazilianTaxCalculationService(strategies);
        var keyGenerator = new NfeAccessKeyGenerator();

        _service = new MlFiscalValidationService(taxService, keyGenerator);
        _context = Substitute.For<IInvoicingContext>();
        _bus = Substitute.For<IMessageBus>();
    }

    private static (ShipperDeclaration Shipper, ReceiverDeclaration Receiver) CreateValidDeclarations()
    {
        var items = new List<DeclaredFiscalItem>
        {
            new(Guid.NewGuid(), "Mechanical Gaming Keyboard", "8471.60.52", 2, 250m, 500m, 1.8m)
        };

        var shipper = new ShipperDeclaration(
            ShipperTaxId: "12345678000195",
            CompanyName: "Tech Logistics SP Ltda",
            OriginState: "SP",
            OriginCity: "São Paulo",
            OriginPostalCode: "01310-100",
            DeclaredItems: items,
            TotalDeclaredValue: 500m,
            DeclaredGrossWeightKg: 1.8m,
            DeclaredCfop: "6102");

        var receiver = new ReceiverDeclaration(
            ReceiverTaxId: "12345678901",
            CustomerName: "Gabriel Ferreira",
            DestinationState: "RJ",
            DestinationCity: "Rio de Janeiro",
            DestinationPostalCode: "22041-001",
            DestinationAddress: "Avenida Atlântica, 1000",
            IsFinalConsumer: true,
            IsTaxContributor: false);

        return (shipper, receiver);
    }

    [Fact]
    public void Validate_WhenConsistentInterstate_ReturnsHighConsistencyAndRecommendedCfop()
    {
        // Arrange
        var (shipper, receiver) = CreateValidDeclarations();

        // Act
        var result = _service.Validate(shipper, receiver);

        // Assert
        result.ShouldNotBeNull();
        result.IsValid.ShouldBeTrue();
        result.ConsistencyScore.ShouldBeGreaterThanOrEqualTo(0.90m);
        result.RiskLevel.ShouldBe("LowRisk");
        result.IsInterstate.ShouldBeTrue();
        result.RecommendedCfop.ShouldBe("6108"); // Final consumer interstate
        result.DiscrepancyFlags.ShouldBeEmpty();
    }

    [Fact]
    public void Validate_WhenPostalCodeConflictsWithState_FlagsJurisdictionMismatch()
    {
        // Arrange
        var (shipper, receiver) = CreateValidDeclarations();
        // Destination CEP is 01310 (SP capital), but state declared is RJ
        var invalidReceiver = receiver with { DestinationPostalCode = "01310-100", DestinationState = "RJ" };

        // Act
        var result = _service.Validate(shipper, invalidReceiver);

        // Assert
        result.DiscrepancyFlags.ShouldContain("StatePostalJurisdictionMismatch");
        result.ConsistencyScore.ShouldBeLessThan(0.90m);
    }

    [Fact]
    public void Validate_WhenInterstateUsesInternalCfop_FlagsConflict()
    {
        // Arrange
        var (shipper, receiver) = CreateValidDeclarations();
        // Declares CFOP 5102 for SP -> RJ interstate shipment
        var invalidShipper = shipper with { DeclaredCfop = "5102" };

        // Act
        var result = _service.Validate(invalidShipper, receiver);

        // Assert
        result.DiscrepancyFlags.ShouldContain("CfopInterstateConflict");
        result.Recommendations.ShouldContain(r => r.Contains("CFOP iniciado por 6"));
    }

    [Fact]
    public void SimulateInvoiceGeneration_CalculatesTaxes_GeneratesKey_AndProducesXmlDigest()
    {
        // Arrange
        var (shipper, receiver) = CreateValidDeclarations();

        // Act
        var result = _service.SimulateInvoiceGeneration(shipper, receiver);

        // Assert
        result.ShouldNotBeNull();
        result.AccessKey.Length.ShouldBe(44);
        result.TotalAmount.ShouldBe(500m);
        result.OriginState.ShouldBe("SP");
        result.DestinationState.ShouldBe("RJ");
        result.TaxBreakdown.IcmsTotal.ShouldBeGreaterThan(0m);
        result.TaxBreakdown.DifalTotal.ShouldBeGreaterThan(0m);
        result.XmlDigest.Length.ShouldBe(64); // SHA256 hex string
    }

    [Fact]
    public async Task MlFiscalValidationHandler_SavesRecordAndPublishesIntegrationEvent()
    {
        // Arrange
        var (shipper, receiver) = CreateValidDeclarations();
        var validations = new List<ShipperReceiverFiscalValidation>().AsQueryable().BuildMockDbSet();
        _context.ShipperReceiverFiscalValidations.Returns(validations);

        var command = new SimulateFiscalInvoiceGenerationCommand(shipper, receiver);

        // Act
        var response = await MlFiscalValidationHandler.Handle(command, _service, _context, _bus, CancellationToken.None);

        // Assert
        response.ShouldNotBeNull();
        response.AccessKey.Length.ShouldBe(44);

        await _context.ShipperReceiverFiscalValidations.Received(1).AddAsync(Arg.Any<ShipperReceiverFiscalValidation>(), Arg.Any<CancellationToken>());
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Any<object>(), Arg.Any<DeliveryOptions?>());
    }
}
