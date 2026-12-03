using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Application.Mqtt;
using Core.Modules.Shipping.Application.Services;
using Core.Modules.Shipping.Domain.Contracts.Services;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Infrastructure.Contexts;
using Core.Modules.Shipping.Infrastructure.Push;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Shipping.Tests;

public class CourierLocationIngressTests
{
    [Fact]
    public void SubscriptionTopic_IsCourierLocation()
    {
        CourierLocationTopics.Subscription.ShouldBe("couriers/+/location");
    }

    [Fact]
    public async Task Apply_MapsLocationJsonOntoTelemetryService()
    {
        var telemetry = Substitute.For<IMqttCourierTelemetryService>();
        var ingress = new CourierLocationIngress(telemetry);
        var shipmentId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        await ingress.ApplyAsync(
            """
            {"shipmentId":"11111111-1111-1111-1111-111111111111","latitude":-23.5,"longitude":-46.5,"speed":18,"heading":90}
            """,
            CancellationToken.None);

        await telemetry.Received(1).ProcessMqttTelemetryAsync(
            shipmentId,
            -23.5,
            -46.5,
            18d,
            90,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Apply_IgnoresMalformedJson()
    {
        var telemetry = Substitute.For<IMqttCourierTelemetryService>();
        var ingress = new CourierLocationIngress(telemetry);

        await ingress.ApplyAsync("{not-json", CancellationToken.None);

        await telemetry.DidNotReceive().ProcessMqttTelemetryAsync(
            Arg.Any<Guid>(),
            Arg.Any<double>(),
            Arg.Any<double>(),
            Arg.Any<double?>(),
            Arg.Any<double?>(),
            Arg.Any<CancellationToken>());
    }
}

public class DeviceSubscriptionPushTests
{
    [Fact]
    public async Task WaypointOnlyUpdate_DoesNotSend_StatusChangeDoes()
    {
        var sender = Substitute.For<IWebPushSender>();
        var logger = Substitute.For<ILogger<ShipmentStatusPushInterceptor>>();
        var interceptor = new ShipmentStatusPushInterceptor(sender, logger);
        var databaseName = Guid.NewGuid().ToString();
        var options = new DbContextOptionsBuilder<ShippingContext>()
            .UseInMemoryDatabase(databaseName)
            .AddInterceptors(interceptor)
            .Options;

        await using var context = new ShippingContext(options);
        var broadcast = Substitute.For<ITrackingBroadcastService>();
        var telemetryLogger = Substitute.For<ILogger<MqttCourierTelemetryService>>();
        var telemetry = new MqttCourierTelemetryService(context, broadcast, telemetryLogger);

        var moving = Shipment.Create(Guid.NewGuid(), "Loggi", Address(), customVerificationCode: "123456");
        moving.Dispatch();
        moving.MarkInTransit();
        context.Shipments.Add(moving);
        context.DeviceSubscriptions.Add(DeviceSubscription.Register(
            "https://push.example/moving",
            "p256dh-moving",
            "auth-moving",
            moving.TrackingNumber));
        await context.SaveChangesAsync();
        sender.ClearReceivedCalls();

        await telemetry.ProcessMqttTelemetryAsync(moving.Id, -23.5, -46.6, 10, 20);

        await sender.DidNotReceive().SendAsync(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());

        var dispatched = Shipment.Create(Guid.NewGuid(), "Loggi", Address(), customVerificationCode: "654321");
        dispatched.Dispatch();
        context.Shipments.Add(dispatched);
        context.DeviceSubscriptions.Add(DeviceSubscription.Register(
            "https://push.example/dispatched",
            "p256dh-dispatched",
            "auth-dispatched",
            dispatched.TrackingNumber));
        await context.SaveChangesAsync();
        sender.ClearReceivedCalls();

        await telemetry.ProcessMqttTelemetryAsync(dispatched.Id, -22.9, -43.2, 30, 180);

        await sender.Received(1).SendAsync(
            "https://push.example/dispatched",
            "p256dh-dispatched",
            "auth-dispatched",
            dispatched.TrackingNumber,
            "InTransit",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task MissingVapidKeys_SkipSendWithoutThrowing()
    {
        var configuration = Substitute.For<IConfiguration>();
        configuration[Arg.Any<string>()].Returns((string?)null);
        var sender = new VapidWebPushSender(configuration, Substitute.For<ILogger<VapidWebPushSender>>());

        await sender.SendAsync(
            "https://push.example/none",
            "p256dh",
            "auth",
            "OE-BR-TEST",
            "Delivered");
    }

    private static RecipientAddress Address() => new()
    {
        Street = "Rua Teste",
        Number = "10",
        City = "São Paulo",
        State = "SP",
        PostalCode = "01000-000"
    };
}
