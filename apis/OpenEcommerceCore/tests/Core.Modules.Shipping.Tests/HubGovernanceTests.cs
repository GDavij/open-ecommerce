using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Application.Handlers;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Xunit;

namespace Core.Modules.Shipping.Tests;

public class HubGovernanceTests
{
    [Fact]
    public async Task UpdateDetails_And_SetStatus_ShouldPersistHubGovernanceChanges()
    {
        await using var context = new ShippingContext(
            new DbContextOptionsBuilder<ShippingContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        var hub = LogisticsHub.Create(
            "CD-GOV-01",
            "Branch Alpha",
            "DistributionCenter",
            "Av Paulista",
            "1000",
            "Bela Vista",
            "Sao Paulo",
            "SP",
            "01310100",
            -23.56,
            -46.65,
            1000,
            100,
            10,
            5,
            4,
            120,
            50);
        context.LogisticsHubs.Add(hub);
        await context.SaveChangesAsync();

        var updated = await ShippingHandler.Handle(
            new UpdateLogisticsHubDetailsCommand(
                hub.Id,
                new UpdateLogisticsHubDetailsRequest
                {
                    Name = "Branch Alpha Updated",
                    City = "Campinas",
                    CapacityUnits = 2000
                }),
            context,
            CancellationToken.None);

        updated.ShouldNotBeNull();
        updated.Name.ShouldBe("Branch Alpha Updated");
        updated.City.ShouldBe("Campinas");
        updated.CapacityUnits.ShouldBe(2000);

        var deactivated = await ShippingHandler.Handle(
            new SetLogisticsHubStatusCommand(hub.Id, "Inactive"),
            context,
            CancellationToken.None);

        deactivated.ShouldNotBeNull();
        deactivated.Status.ShouldBe("Inactive");
    }
}
