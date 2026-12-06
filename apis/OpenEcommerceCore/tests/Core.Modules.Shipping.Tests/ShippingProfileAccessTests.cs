using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.API;
using Core.Modules.Shipping.API.Hubs;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Infrastructure.Contexts;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Shipping.Tests;

public class ShippingProfileAccessTests
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(null, false)]
    public async Task Tracking_hub_checks_the_issuer_assignment_before_subscribing(bool? assigned, bool allowed)
    {
        await using var context = new ShippingContext(new DbContextOptionsBuilder<ShippingContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var courier = Guid.NewGuid();
        var shipment = Shipment.Create(Guid.NewGuid(), "Synthetic profile check", new RecipientAddress {
            Street = "Synthetic", Number = "1", Neighborhood = "Test", City = "Sao Paulo", State = "SP", PostalCode = "00000000"
        });
        shipment.Dispatch(assigned == null ? null : assigned.Value ? courier : Guid.NewGuid());
        context.Shipments.Add(shipment); await context.SaveChangesAsync();
        var claims = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "Driver"), new Claim("courier_id", courier.ToString()) }, "test");
        var caller = Substitute.For<HubCallerContext>(); caller.User.Returns(new ClaimsPrincipal(claims)); caller.ConnectionId.Returns("synthetic-connection");
        var groups = Substitute.For<IGroupManager>();
        var hub = new TrackingHub(context) { Context = caller, Groups = groups };
        (await ShippingProfileAccess.CanReadShipment(context, caller.User!, shipment.Id, CancellationToken.None)).ShouldBe(allowed);
        if (allowed) {
            await hub.JoinShipmentTracking(shipment.TrackingNumber);
            await groups.Received(1).AddToGroupAsync(caller.ConnectionId, "shipment_" + shipment.TrackingNumber.ToUpperInvariant(), Arg.Any<CancellationToken>());
        } else {
            await Should.ThrowAsync<HubException>(() => hub.JoinShipmentTracking(shipment.TrackingNumber));
            await groups.DidNotReceive().AddToGroupAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        }
    }

    [Fact]
    public async Task Unlinked_driver_cannot_subscribe_to_an_unassigned_parcel()
    {
        await using var context = new ShippingContext(new DbContextOptionsBuilder<ShippingContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var shipment = Shipment.Create(Guid.NewGuid(), "Synthetic", new RecipientAddress {
            Street = "Synthetic", Number = "1", Neighborhood = "Test", City = "Sao Paulo", State = "SP", PostalCode = "00000000"
        });
        context.Shipments.Add(shipment); await context.SaveChangesAsync();
        var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "Driver") }, "test"));
        (await ShippingProfileAccess.CanReadTracking(context, user, shipment.TrackingNumber, CancellationToken.None)).ShouldBeFalse();
    }
}
