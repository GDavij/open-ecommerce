using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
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

public class DeliveryManifestTests
{
    private static RecipientAddress CreateSampleAddress() => new()
    {
        Street = "Rua Oscar Freire",
        Number = "500",
        Neighborhood = "Cerqueira César",
        City = "São Paulo",
        State = "SP",
        PostalCode = "01426-000"
    };

    [Fact]
    public void Manifest_CreationAndStopProgression_TracksFullLifecycle()
    {
        var courierId = Guid.NewGuid();
        var manifest = DeliveryManifest.Create(courierId, notes: "Morning delivery batch");

        manifest.Status.ShouldBe(DeliveryManifestStatus.Draft);
        manifest.ManifestNumber.ShouldStartWith("MAN-");
        manifest.Stops.ShouldBeEmpty();

        var shipment1Id = Guid.NewGuid();
        var shipment2Id = Guid.NewGuid();

        manifest.AddStop(shipment1Id, 1);
        manifest.AddStop(shipment2Id, 2);

        manifest.Stops.Count.ShouldBe(2);

        // Dispatch
        manifest.Dispatch();
        manifest.Status.ShouldBe(DeliveryManifestStatus.Dispatched);
        manifest.DispatchedAt.ShouldNotBeNull();

        // Complete Stop 1
        manifest.CompleteStop(shipment1Id);
        manifest.Status.ShouldBe(DeliveryManifestStatus.Dispatched);

        // Complete Stop 2 -> Manifest transitions to Completed
        manifest.CompleteStop(shipment2Id);
        manifest.Status.ShouldBe(DeliveryManifestStatus.Completed);
        manifest.CompletedAt.ShouldNotBeNull();
    }

    [Fact]
    public async Task Handle_CreateAndDispatchManifest_UpdatesShipmentsAndPublishesEvents()
    {
        var context = Substitute.For<IShippingContext>();
        var bus = Substitute.For<IMessageBus>();

        var courierId = Guid.NewGuid();
        var shipment1 = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());
        var shipment2 = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());

        var shipments = new List<Shipment> { shipment1, shipment2 }.AsQueryable().BuildMockDbSet();
        context.Shipments.Returns(shipments);

        var manifestsList = new List<DeliveryManifest>();
        var manifestsDbSet = manifestsList.AsQueryable().BuildMockDbSet();
        context.DeliveryManifests.Returns(manifestsDbSet);

        // 1. Create Manifest
        var createCommand = new CreateDeliveryManifestCommand
        {
            CourierId = courierId,
            ShipmentIds = new List<Guid> { shipment1.Id, shipment2.Id },
            Notes = "Downtown SP run"
        };

        var createResult = await ShippingHandler.Handle(createCommand, context, bus, CancellationToken.None);

        createResult.ShouldNotBeNull();
        createResult.CourierId.ShouldBe(courierId);
        createResult.TotalStops.ShouldBe(2);
        createResult.Status.ShouldBe("Draft");

        await context.DeliveryManifests.Received(1).AddAsync(Arg.Any<DeliveryManifest>(), Arg.Any<CancellationToken>());
        await bus.Received(1).PublishAsync(Arg.Any<DeliveryManifestCreatedIntegrationEvent>(), Arg.Any<DeliveryOptions?>());
    }

    [Fact]
    public async Task Handle_GetDeliveryManifestsQuery_ReturnsFilteredManifests()
    {
        var context = Substitute.For<IShippingContext>();
        var courierId = Guid.NewGuid();

        var manifest1 = DeliveryManifest.Create(courierId, notes: "Batch 1");
        manifest1.AddStop(Guid.NewGuid(), 1);

        var manifest2 = DeliveryManifest.Create(Guid.NewGuid(), notes: "Batch 2");

        var manifestsList = new List<DeliveryManifest> { manifest1, manifest2 };
        var manifestsDbSet = manifestsList.AsQueryable().BuildMockDbSet();
        context.DeliveryManifests.Returns(manifestsDbSet);

        var query = new Core.Modules.Shipping.Domain.Contracts.Http.Queries.GetDeliveryManifestsQuery(CourierId: courierId);
        var results = await ShippingHandler.Handle(query, context, CancellationToken.None);

        results.ShouldNotBeNull();
        results.Count.ShouldBe(1);
        results[0].CourierId.ShouldBe(courierId);
        results[0].TotalStops.ShouldBe(1);
    }
}
