using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Enums;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;
using Core.Modules.Shipping.Application.Handlers;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Contracts.Services;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Domain.Enums;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Shipping.Tests;

public class ShipmentDeliveryFailureTests
{
    private static RecipientAddress CreateSampleAddress() => new()
    {
        Street = "Av. Brigadeiro Faria Lima",
        Number = "3477",
        Neighborhood = "Itaim Bibi",
        City = "São Paulo",
        State = "SP",
        PostalCode = "01452-000"
    };

    [Fact]
    public void RecordDeliveryAttemptFailed_FirstAttempt_SetsDeliveryAttemptFailedStatusAndIncrementsCounter()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        shipment.Dispatch();

        shipment.RecordDeliveryAttemptFailed(DeliveryFailureReason.RecipientAbsent, "Nobody answered the bell", "https://s3.aws.com/proof/absent.jpg");

        shipment.DeliveryAttemptsCount.ShouldBe(1);
        shipment.Status.ShouldBe(ShipmentStatus.DeliveryAttemptFailed);
        shipment.LastDeliveryFailureReason.ShouldBe(DeliveryFailureReason.RecipientAbsent.ToString());
        shipment.LastDeliveryFailureNotes.ShouldBe("Nobody answered the bell");
        shipment.DeliveryProofPhotoUrl.ShouldBe("https://s3.aws.com/proof/absent.jpg");
    }

    [Fact]
    public void RecordDeliveryAttemptFailed_OnThirdAttempt_TransitionsToReturnedToSender()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        shipment.Dispatch();

        shipment.RecordDeliveryAttemptFailed(DeliveryFailureReason.RecipientAbsent, "Attempt 1");
        shipment.Status.ShouldBe(ShipmentStatus.DeliveryAttemptFailed);

        shipment.RecordDeliveryAttemptFailed(DeliveryFailureReason.RecipientAbsent, "Attempt 2");
        shipment.Status.ShouldBe(ShipmentStatus.DeliveryAttemptFailed);

        shipment.RecordDeliveryAttemptFailed(DeliveryFailureReason.RecipientAbsent, "Attempt 3 - Final SLA breach");
        shipment.Status.ShouldBe(ShipmentStatus.ReturnedToSender);
        shipment.DeliveryAttemptsCount.ShouldBe(3);
    }

    [Fact]
    public void RecordDeliveryAttemptFailed_WhenRecipientRefusesOrDamaged_ImmediatelyReturnsToSender()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        shipment.Dispatch();

        shipment.RecordDeliveryAttemptFailed(DeliveryFailureReason.RecipientRefused, "Customer refused box: incorrect size");

        shipment.DeliveryAttemptsCount.ShouldBe(1);
        shipment.Status.ShouldBe(ShipmentStatus.ReturnedToSender);
    }

    [Fact]
    public void Deliver_WithProofPhotoUrl_StoresProofPhotoUrl()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        shipment.Dispatch();

        var pin = shipment.DeliveryVerificationCode;
        shipment.Deliver(pin, "Delivered to concierge", "https://s3.aws.com/proof/pod.jpg");

        shipment.Status.ShouldBe(ShipmentStatus.Delivered);
        shipment.DeliveryNotes.ShouldBe("Delivered to concierge");
        shipment.DeliveryProofPhotoUrl.ShouldBe("https://s3.aws.com/proof/pod.jpg");
    }

    [Fact]
    public async Task Handle_RecordDeliveryFailure_PublishesEventAndUpdatesDatabase()
    {
        var context = Substitute.For<IShippingContext>();
        var bus = Substitute.For<IMessageBus>();
        var broadcast = Substitute.For<ITrackingBroadcastService>();

        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        shipment.Dispatch();

        var shipments = new List<Shipment> { shipment }.AsQueryable().BuildMockDbSet();
        context.Shipments.Returns(shipments);

        var command = new RecordDeliveryFailureCommand
        {
            ShipmentId = shipment.Id,
            Reason = DeliveryFailureReason.AddressNotFound,
            Notes = "Street number does not exist on map",
            ProofPhotoUrl = "https://s3.aws.com/pod/address_not_found.jpg"
        };

        var response = await ShippingHandler.Handle(command, context, bus, broadcast, CancellationToken.None);

        response.ShouldNotBeNull();
        response.Status.ShouldBe("DeliveryAttemptFailed");
        response.DeliveryAttemptsCount.ShouldBe(1);
        response.LastDeliveryFailureReason.ShouldBe("AddressNotFound");

        await context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await bus.Received(1).PublishAsync(Arg.Any<ShipmentDeliveryFailedIntegrationEvent>(), Arg.Any<DeliveryOptions?>());
    }
}
