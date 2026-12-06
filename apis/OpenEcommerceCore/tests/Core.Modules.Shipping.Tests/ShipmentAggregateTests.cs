using System;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Domain.Enums;
using Shouldly;
using Xunit;

namespace Core.Modules.Shipping.Tests;

public class ShipmentAggregateTests
{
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
    public void Create_InitializesShipmentInPreparingStatusWithGeneratedTrackingCode()
    {
        var orderId = Guid.NewGuid();
        var shipment = Shipment.Create(orderId, "Correios Sedex", CreateSampleAddress());

        shipment.ShouldNotBeNull();
        shipment.OrderId.ShouldBe(orderId);
        shipment.Status.ShouldBe(ShipmentStatus.Preparing);
        shipment.CarrierName.ShouldBe("Correios Sedex");
        shipment.TrackingNumber.ShouldStartWith("OE-BR-");
        shipment.Waypoints.ShouldBeEmpty();
    }

    [Fact]
    public void Dispatch_TransitionsStatusToDispatchedAndAssignsCourier()
    {
        var courierId = Guid.NewGuid();
        var shipment = Shipment.Create(Guid.NewGuid(), "Loggi", CreateSampleAddress());

        shipment.Dispatch(courierId, DateTime.UtcNow.AddDays(1));

        shipment.Status.ShouldBe(ShipmentStatus.Dispatched);
        shipment.CourierId.ShouldBe(courierId);
        shipment.EstimatedDeliveryTime.ShouldNotBeNull();
    }

    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Create_and_dispatch_store_ETA_as_UTC(DateTimeKind kind)
    {
        var input = new DateTime(2026, 11, 22, 12, 0, 0, kind);
        var expected = kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(input, DateTimeKind.Utc)
            : input.ToUniversalTime();
        var shipment = Shipment.Create(Guid.NewGuid(), "Synthetic ETA check", CreateSampleAddress(), estimatedDelivery: input);
        shipment.EstimatedDeliveryTime.ShouldBe(expected);
        shipment.EstimatedDeliveryTime!.Value.Kind.ShouldBe(DateTimeKind.Utc);

        shipment.Dispatch(Guid.NewGuid(), input.AddHours(1));
        shipment.EstimatedDeliveryTime.ShouldBe(expected.AddHours(1));
        shipment.EstimatedDeliveryTime!.Value.Kind.ShouldBe(DateTimeKind.Utc);
    }

    [Fact]
    public void AddWaypoint_AppendsCoordinatesToRouteHistory()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "Total Express", CreateSampleAddress());
        shipment.Dispatch();

        var waypoint = shipment.AddWaypoint(-23.55052, -46.633308, 45.0, 180.0);

        waypoint.ShouldNotBeNull();
        waypoint.Latitude.ShouldBe(-23.55052);
        waypoint.Longitude.ShouldBe(-46.633308);
        shipment.Waypoints.Count.ShouldBe(1);
    }

    [Fact]
    public void Deliver_WithValidClientVerificationCode_TransitionsStatusToDelivered()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "FedEx", CreateSampleAddress());
        shipment.Dispatch();

        var validCode = shipment.DeliveryVerificationCode;
        validCode.Length.ShouldBe(6);

        shipment.Deliver(validCode, "Received by concierge");

        shipment.Status.ShouldBe(ShipmentStatus.Delivered);
        shipment.DeliveredAt.ShouldNotBeNull();
        shipment.DeliveryNotes.ShouldBe("Received by concierge");
    }

    [Fact]
    public void Deliver_WithInvalidClientVerificationCode_ThrowsInvalidOperationException()
    {
        var shipment = Shipment.Create(Guid.NewGuid(), "FedEx", CreateSampleAddress());
        shipment.Dispatch();

        var ex = Should.Throw<InvalidOperationException>(() =>
        {
            shipment.Deliver("000000", "Attempted fake delivery");
        });

        ex.Message.ShouldContain("Invalid delivery verification code");
        shipment.Status.ShouldBe(ShipmentStatus.Dispatched);
    }
}
