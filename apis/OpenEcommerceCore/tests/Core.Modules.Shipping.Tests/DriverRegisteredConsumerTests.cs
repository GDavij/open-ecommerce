using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.Shipping.Application.Consumers;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Xunit;

namespace Core.Modules.Shipping.Tests;

public class DriverRegisteredConsumerTests
{
    [Fact]
    public async Task Driver_registration_preserves_HR_identity_name_and_phone()
    {
        await using var context = Context();
        var driver = new DriverRegisteredIntegrationEvent(Guid.NewGuid(), "Synthetic Driver", "11900000000");

        await new DriverRegisteredConsumer().Handle(driver, context, CancellationToken.None);

        var courier = await context.Couriers.SingleAsync();
        courier.Id.ShouldBe(driver.CollaboratorId);
        courier.Name.ShouldBe(driver.Name);
        courier.PhoneNumber.ShouldBe(driver.PhoneNumber);
        courier.IsActive.ShouldBeTrue();
    }

    [Fact]
    public async Task Redelivery_after_reopening_context_does_not_duplicate_or_reactivate_driver()
    {
        var options = new DbContextOptionsBuilder<ShippingContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var driver = new DriverRegisteredIntegrationEvent(Guid.NewGuid(), "Synthetic Driver", "11900000000");
        var consumer = new DriverRegisteredConsumer();
        await using (var first = new ShippingContext(options))
        {
            await consumer.Handle(driver, first, CancellationToken.None);
            var courier = await first.Couriers.SingleAsync();
            courier.Deactivate();
            await first.SaveChangesAsync();
        }

        await using var reopened = new ShippingContext(options);
        await consumer.Handle(driver with { Name = "Stale registration name" }, reopened, CancellationToken.None);

        (await reopened.Couriers.CountAsync()).ShouldBe(1);
        var preserved = await reopened.Couriers.SingleAsync();
        preserved.IsActive.ShouldBeFalse();
        preserved.Name.ShouldBe(driver.Name);
    }

    [Fact]
    public void Empty_staff_identity_is_rejected()
    {
        Should.Throw<ArgumentException>(() => Courier.RegisterDriver(Guid.Empty, "Synthetic", "11900000000"));
    }

    private static ShippingContext Context() => new(new DbContextOptionsBuilder<ShippingContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
}
