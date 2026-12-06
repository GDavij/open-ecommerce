using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Dtos;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Integration.Tests;

public class DriverProvisioningRoutingTests
{
    [Fact]
    public async Task Collaborator_search_routes_to_the_registered_HR_query_handler()
    {
        var probe = new SearchProbe();
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ISearchCollaboratorsQueryHandler>();
                services.AddSingleton<ISearchCollaboratorsQueryHandler>(probe);
            }));
        var client = factory.CreateClient();
        using var token = JsonDocument.Parse(await client.GetStringAsync("/api/system/v1/dev-token"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", token.RootElement.GetProperty("token").GetString());

        var response = await client.GetAsync("/api/human-resources/v1/Collaborators?SearchTerm=synthetic-driver");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        probe.SearchTerm.ShouldBe("synthetic-driver");
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        body.RootElement[0].GetProperty("id").GetGuid().ShouldBe(probe.Id);
    }

    [Fact]
    public async Task HR_created_event_routes_to_UserAccess_with_driver_role_and_identity_intact()
    {
        var probe = new ProvisioningProbe();
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ICreateCollaboratorCommandHandler>();
                services.AddSingleton<ICreateCollaboratorCommandHandler>(probe);
            }));
        var created = new CollaboratorCreatedDto
        {
            Id = Guid.NewGuid(), Email = "synthetic-driver@example.invalid", Role = "Driver"
        };
        using var scope = factory.Services.CreateScope();
        var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        await bus.InvokeAsync(CreatedCollaboratorIntegrationEvent.CreateEvent(created));

        probe.Received.ShouldNotBeNull();
        probe.Received.CollaboratorCreated.Id.ShouldBe(created.Id);
        probe.Received.CollaboratorCreated.Role.ShouldBe("Driver");
        probe.Received.CollaboratorCreated.Email.ShouldBe(created.Email);
    }

    [Fact]
    public async Task New_HR_driver_is_selectable_from_the_courier_roster_and_assignable_to_a_shipment()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        using var token = JsonDocument.Parse(await client.GetStringAsync("/api/system/v1/dev-token"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", token.RootElement.GetProperty("token").GetString());
        var unique = Guid.NewGuid().ToString("N");
        var email = $"synthetic-{unique}@example.invalid";
        var phone = "119" + DateTime.UtcNow.Ticks.ToString()[^8..];
        var created = await client.PostAsJsonAsync("/api/human-resources/v1/Collaborators", new
        {
            firstName = "Synthetic", lastName = unique, description = "Synthetic roster verification",
            age = 30, email, phone, password = unique + "!Aa1", role = "Driver",
            contracts = new[] { new { name = "Synthetic", sector = 1, contributionsYears = Array.Empty<object>(),
                startDate = DateTime.UtcNow, endDate = DateTime.UtcNow.AddYears(1), monthlySalary = 1500, broken = false } },
            socialLinks = Array.Empty<object>(), addresses = Array.Empty<object>()
        });
        created.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var staff = JsonDocument.Parse(await client.GetStringAsync(
            "/api/human-resources/v1/Collaborators?SearchTerm=" + Uri.EscapeDataString(email)));
        var id = staff.RootElement.EnumerateArray().Single(x => x.GetProperty("email").GetString() == email).GetProperty("id").GetGuid();

        JsonElement courier = default;
        for (var attempt = 0; attempt < 100; attempt++)
        {
            using var roster = JsonDocument.Parse(await client.GetStringAsync("/api/showcase/v1/couriers"));
            var matches = roster.RootElement.EnumerateArray().Where(x => x.GetProperty("id").GetGuid() == id).ToArray();
            if (matches.Length == 1) { courier = matches[0].Clone(); break; }
            await Task.Delay(100);
        }
        courier.ValueKind.ShouldBe(JsonValueKind.Object, "HR driver registration must reach the Shipping roster");
        courier.GetProperty("name").GetString().ShouldBe("Synthetic " + unique);
        courier.GetProperty("phoneNumber").GetString().ShouldBe(phone);

        var dispatch = await client.PostAsJsonAsync("/api/shipping/v1/Shipments", new
        {
            orderId = Guid.NewGuid(), courierId = courier.GetProperty("id").GetGuid(), carrierName = "Synthetic roster check",
            street = "Synthetic Street", number = "1", neighborhood = "Test", city = "Sao Paulo", state = "SP", postalCode = "00000000"
        });
        dispatch.StatusCode.ShouldBe(HttpStatusCode.Created);
        using var shipment = JsonDocument.Parse(await dispatch.Content.ReadAsStringAsync());
        shipment.RootElement.GetProperty("courierId").GetGuid().ShouldBe(id);

        (await client.PostAsJsonAsync($"/api/showcase/v1/couriers/{id}/active", new { active = false })).StatusCode.ShouldBe(HttpStatusCode.OK);
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IMessageBus>().InvokeAsync(
            new DriverRegisteredIntegrationEvent(id, "Stale registration", phone));
        using var after = JsonDocument.Parse(await client.GetStringAsync("/api/showcase/v1/couriers"));
        var retained = after.RootElement.EnumerateArray().Where(x => x.GetProperty("id").GetGuid() == id).ToArray();
        retained.Length.ShouldBe(1);
        retained[0].GetProperty("isActive").GetBoolean().ShouldBeFalse();
        retained[0].GetProperty("name").GetString().ShouldBe("Synthetic " + unique);
    }

    [Fact]
    public async Task Dispatch_accepts_an_offset_ETA_and_persists_the_same_instant_in_UTC()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        using var token = JsonDocument.Parse(await client.GetStringAsync("/api/system/v1/dev-token"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", token.RootElement.GetProperty("token").GetString());
        var response = await client.PostAsJsonAsync("/api/shipping/v1/Shipments", new
        {
            orderId = Guid.NewGuid(), carrierName = "Synthetic offset ETA check",
            street = "Synthetic Street", number = "1", neighborhood = "Test", city = "Sao Paulo", state = "SP", postalCode = "00000000",
            estimatedDeliveryTime = "2026-11-22T12:00:00-03:00"
        });
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        using var result = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var actual = result.RootElement.GetProperty("estimatedDeliveryTime").GetDateTime();
        actual.ShouldBe(new DateTime(2026, 11, 22, 15, 0, 0, DateTimeKind.Utc));
        actual.Kind.ShouldBe(DateTimeKind.Utc);
        var tracking = result.RootElement.GetProperty("trackingNumber").GetString();
        using var persisted = JsonDocument.Parse(await client.GetStringAsync("/api/shipping/v1/Shipments/" + tracking));
        persisted.RootElement.GetProperty("estimatedDeliveryTime").GetDateTime().ShouldBe(actual);
    }

    private sealed class SearchProbe : ISearchCollaboratorsQueryHandler
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string? SearchTerm { get; private set; }
        public Task<List<SearchCollaboratorsQueryResponse>> Handle(
            SearchCollaboratorsQuery request, CancellationToken cancellationToken)
        {
            SearchTerm = request.SearchTerm;
            return Task.FromResult(new List<SearchCollaboratorsQueryResponse>
            {
                new() { Id = Id, FullName = "Synthetic Driver", Email = "synthetic-driver@example.invalid" }
            });
        }
    }

    private sealed class ProvisioningProbe : ICreateCollaboratorCommandHandler
    {
        public CreatedCollaboratorIntegrationEvent? Received { get; private set; }
        public Task Handle(CreatedCollaboratorIntegrationEvent message, CancellationToken cancellationToken = default)
        {
            Received = message;
            return Task.CompletedTask;
        }
    }
}
