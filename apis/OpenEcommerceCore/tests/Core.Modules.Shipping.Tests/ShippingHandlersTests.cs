using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Application.Handlers;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Contracts.Http.Queries;
using Core.Modules.Shipping.Domain.Contracts.Services;
using Core.Modules.Shipping.Domain.Entities;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Shipping.Tests;

public class ShippingHandlersTests
{
    private readonly IShippingContext _context;
    private readonly IMessageBus _bus;
    private readonly ITrackingBroadcastService _broadcast;

    public ShippingHandlersTests()
    {
        _context = Substitute.For<IShippingContext>();
        _bus = Substitute.For<IMessageBus>();
        _broadcast = Substitute.For<ITrackingBroadcastService>();
    }

    [Fact]
    public async Task DispatchShipment_PersistsShipmentAndPublishesIntegrationEvent()
    {
        var shipments = new List<Shipment>().AsQueryable().BuildMockDbSet();
        _context.Shipments.Returns(shipments);

        var command = new DispatchShipmentCommand
        {
            OrderId = Guid.NewGuid(),
            CarrierName = "Jadlog",
            Street = "Rua das Flores",
            Number = "123",
            City = "Curitiba",
            State = "PR",
            PostalCode = "80000-000",
            EstimatedDeliveryTime = DateTime.UtcNow.AddDays(2)
        };

        var result = await ShippingHandler.Handle(command, _context, _bus, CancellationToken.None);

        result.ShouldNotBeNull();
        result.CarrierName.ShouldBe("Jadlog");
        result.TrackingNumber.ShouldStartWith("OE-BR-");

        await _context.Shipments.Received(1).AddAsync(Arg.Any<Shipment>(), Arg.Any<CancellationToken>());
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Any<object>(), Arg.Any<DeliveryOptions?>());
    }

    [Fact]
    public async Task RecordWaypoint_AppendsLocationAndBroadcastsOverSignalR()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "DirectLog", new RecipientAddress
        {
            Street = "Rua Teste",
            Number = "10",
            City = "São Paulo",
            State = "SP",
            PostalCode = "01000-000"
        });
        shipment.Dispatch();

        var shipments = new List<Shipment> { shipment }.AsQueryable().BuildMockDbSet();
        _context.Shipments.Returns(shipments);

        var command = new RecordWaypointCommand
        {
            ShipmentId = shipment.Id,
            Latitude = -25.4284,
            Longitude = -49.2733,
            Speed = 60.0,
            Heading = 90.0
        };

        var result = await ShippingHandler.Handle(command, _context, _broadcast, CancellationToken.None);

        result.ShouldNotBeNull();
        result.Latitude.ShouldBe(-25.4284);
        result.Longitude.ShouldBe(-49.2733);

        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _broadcast.Received(1).BroadcastLocationUpdateAsync(
            shipment.TrackingNumber,
            command.Latitude,
            command.Longitude,
            command.Speed,
            command.Heading,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetShipmentTracking_ReturnsCurrentStatusAndRouteHistory()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Azul Cargo", new RecipientAddress
        {
            Street = "Av. Brasil",
            Number = "500",
            City = "Rio de Janeiro",
            State = "RJ",
            PostalCode = "20000-000"
        });
        shipment.Dispatch();
        shipment.AddWaypoint(-22.9068, -43.1729);

        var shipments = new List<Shipment> { shipment }.AsQueryable().BuildMockDbSet();
        _context.Shipments.Returns(shipments);

        var query = new GetShipmentTrackingQuery { TrackingNumber = shipment.TrackingNumber };

        var result = await ShippingHandler.Handle(query, _context, CancellationToken.None);

        result.ShouldNotBeNull();
        result.TrackingNumber.ShouldBe(shipment.TrackingNumber);
        result.RouteHistory.Count.ShouldBe(1);
        result.LastKnownLocation.ShouldNotBeNull();
        result.LastKnownLocation!.Latitude.ShouldBe(-22.9068);
    }

    [Fact]
    public async Task DeliverShipment_WithCorrectVerificationCode_DeliversAndBroadcasts()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Mandaê", new RecipientAddress
        {
            Street = "Rua Central",
            Number = "100",
            City = "São Paulo",
            State = "SP",
            PostalCode = "01000-000"
        });
        shipment.Dispatch();

        var shipments = new List<Shipment> { shipment }.AsQueryable().BuildMockDbSet();
        _context.Shipments.Returns(shipments);

        var command = new DeliverShipmentCommand
        {
            ShipmentId = shipment.Id,
            VerificationCode = shipment.DeliveryVerificationCode,
            DeliveryNotes = "Left with doorman"
        };

        var result = await ShippingHandler.Handle(command, _context, _bus, _broadcast, CancellationToken.None);

        result.ShouldNotBeNull();
        result.Status.ShouldBe("Delivered");
        result.DeliveredAt.ShouldNotBeNull();

        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _broadcast.Received(1).BroadcastStatusChangedAsync(shipment.TrackingNumber, "Delivered", Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Any<object>(), Arg.Any<DeliveryOptions?>());
    }
}
