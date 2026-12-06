using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.Commands.Invoicing;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;
using Core.Modules.Shipping.Application.Handlers;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Domain.Enums;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Shipping.Tests;

public class ShipmentFiscalIntakeTests
{
    private const string Valid44DigitKey = "35231012345678000195550010000000011234567890";

    private static RecipientAddress CreateSampleAddress() => new()
    {
        Street = "Av. Paulista",
        Number = "1000",
        Neighborhood = "Bela Vista",
        City = "São Paulo",
        State = "SP",
        PostalCode = "01310-100"
    };

    [Fact]
    public void ApproveFiscalIntake_SetsVerifiedStatusAndNotes()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());

        shipment.FiscalIntakeStatus.ShouldBe(FiscalIntakeStatus.Pending);
        shipment.FiscalAccessKey.ShouldBeNull();

        shipment.ApproveFiscalIntake(Valid44DigitKey, "OCR Verified successfully");

        shipment.FiscalIntakeStatus.ShouldBe(FiscalIntakeStatus.Verified);
        shipment.FiscalAccessKey.ShouldBe(Valid44DigitKey);
        shipment.FiscalIntakeNotes.ShouldBe("OCR Verified successfully");
        shipment.FiscalIntakeVerifiedAt.ShouldNotBeNull();
    }

    [Fact]
    public void ApproveFiscalIntake_WithInvalidKeyLength_ThrowsArgumentException()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());

        Should.Throw<ArgumentException>(() => shipment.ApproveFiscalIntake("SHORT-KEY", "Notes"));
    }

    [Fact]
    public void RejectFiscalIntake_SetsFiscalHoldStatus()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());

        shipment.RejectFiscalIntake("Checksum failed on SEFAZ Modulo 11");

        shipment.FiscalIntakeStatus.ShouldBe(FiscalIntakeStatus.FiscalHold);
        shipment.FiscalIntakeNotes.ShouldBe("Checksum failed on SEFAZ Modulo 11");
    }

    [Fact]
    public void Dispatch_WhenUnderFiscalHold_ThrowsInvalidOperationException()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        shipment.RejectFiscalIntake("Suspicious tax amount detected.");

        var ex = Should.Throw<InvalidOperationException>(() => shipment.Dispatch());
        ex.Message.ShouldContain("FiscalHold");
    }

    [Fact]
    public void Dispatch_WhenVerified_TransitionsToDispatched()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        shipment.ApproveFiscalIntake(Valid44DigitKey);

        shipment.Dispatch();

        shipment.Status.ShouldBe(ShipmentStatus.Dispatched);
    }

    [Fact]
    public async Task Handle_VerifyShipmentFiscalIntake_WhenValid_ApprovesAndPublishesOutboxEvent()
    {
        var context = Substitute.For<IShippingContext>();
        var bus = Substitute.For<IMessageBus>();

        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        var shipments = new List<Shipment> { shipment }.AsQueryable().BuildMockDbSet();
        context.Shipments.Returns(shipments);

        bus.InvokeAsync<AnalyzeFiscalDocumentIntegrationResponse>(
            Arg.Any<AnalyzeFiscalDocumentIntegrationCommand>(),
            Arg.Any<CancellationToken>())
            .Returns(new AnalyzeFiscalDocumentIntegrationResponse(
                Valid44DigitKey,
                "12345678000195",
                "98765432000100",
                250.00m,
                30.00m,
                4.13m,
                19.00m,
                53.13m,
                0.98m,
                "DANFE",
                "AwsTextract",
                true,
                "All tax balances and check digits validated successfully."));

        var command = new VerifyShipmentFiscalIntakeCommand
        {
            ShipmentId = shipment.Id,
            DanfeDocumentContent = "Simulated DANFE document photo payload",
            ProviderName = "AwsTextract"
        };

        var response = await ShippingHandler.Handle(command, context, bus, CancellationToken.None);

        response.ShouldNotBeNull();
        response.IsApproved.ShouldBeTrue();
        response.FiscalIntakeStatus.ShouldBe("Verified");
        response.FiscalAccessKey.ShouldBe(Valid44DigitKey);

        shipment.FiscalIntakeStatus.ShouldBe(FiscalIntakeStatus.Verified);
        await context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await bus.Received(1).PublishAsync(Arg.Any<ShipmentFiscalIntakeApprovedIntegrationEvent>(), Arg.Any<DeliveryOptions?>());
    }

    [Fact]
    public async Task Handle_VerifyShipmentFiscalIntake_WhenInvalidChecksum_RejectsToFiscalHold()
    {
        var context = Substitute.For<IShippingContext>();
        var bus = Substitute.For<IMessageBus>();

        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        var shipments = new List<Shipment> { shipment }.AsQueryable().BuildMockDbSet();
        context.Shipments.Returns(shipments);

        bus.InvokeAsync<AnalyzeFiscalDocumentIntegrationResponse>(
            Arg.Any<AnalyzeFiscalDocumentIntegrationCommand>(),
            Arg.Any<CancellationToken>())
            .Returns(new AnalyzeFiscalDocumentIntegrationResponse(
                Valid44DigitKey,
                "12345678000195",
                "98765432000100",
                250.00m,
                30.00m,
                4.13m,
                19.00m,
                53.13m,
                0.98m,
                "DANFE",
                "AwsTextract",
                false,
                "SEFAZ Modulo 11 check digit verification failed."));

        var command = new VerifyShipmentFiscalIntakeCommand
        {
            ShipmentId = shipment.Id,
            DanfeDocumentContent = "Tampered DANFE text",
            ProviderName = "AwsTextract"
        };

        var response = await ShippingHandler.Handle(command, context, bus, CancellationToken.None);

        response.ShouldNotBeNull();
        response.IsApproved.ShouldBeFalse();
        response.FiscalIntakeStatus.ShouldBe("FiscalHold");

        shipment.FiscalIntakeStatus.ShouldBe(FiscalIntakeStatus.FiscalHold);
        await context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await bus.DidNotReceive().PublishAsync(Arg.Any<ShipmentFiscalIntakeApprovedIntegrationEvent>(), Arg.Any<DeliveryOptions?>());
    }
}
