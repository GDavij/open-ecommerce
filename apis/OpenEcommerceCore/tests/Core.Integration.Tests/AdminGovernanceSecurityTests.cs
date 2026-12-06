using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Core.Modules.Shared.MultiTenancy;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

public class AdminGovernanceSecurityTests
{
    private static WebApplicationFactory<Program> Factory() => new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = ProfileTestAuthHandler.Scheme;
                options.DefaultChallengeScheme = ProfileTestAuthHandler.Scheme;
                options.DefaultForbidScheme = ProfileTestAuthHandler.Scheme;
            }).AddScheme<AuthenticationSchemeOptions, ProfileTestAuthHandler>(ProfileTestAuthHandler.Scheme, _ => { });
        }));

    private static HttpClient Client(WebApplicationFactory<Program> factory, string role)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", role);
        client.DefaultRequestHeaders.Add("X-Test-Email", "admin@example.invalid");
        return client;
    }

    [Fact]
    public async Task Administrator_can_manage_tenants_and_non_admins_are_forbidden()
    {
        await using var factory = Factory();
        using var admin = Client(factory, "Administrator");

        var slug = $"gov-{Guid.NewGuid():N}".Substring(0, 12);
        var createRes = await admin.PostAsJsonAsync("/api/system/v1/Tenants", new
        {
            name = "Governance Workspace",
            slug,
            planTier = ESaasPlanTier.Professional,
            contactEmail = "ops@example.invalid"
        });
        createRes.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await createRes.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetString()!;

        var updateRes = await admin.PutAsJsonAsync($"/api/system/v1/Tenants/{id}", new
        {
            name = "Governance Workspace Updated",
            contactEmail = "ops2@example.invalid",
            planTier = ESaasPlanTier.Enterprise
        });
        updateRes.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await updateRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("name").GetString().ShouldBe("Governance Workspace Updated");

        var suspendRes = await admin.PostAsJsonAsync($"/api/system/v1/Tenants/{id}/status", new { status = ETenantStatus.Suspended });
        suspendRes.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await suspendRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("status").GetInt32().ShouldBe((int)ETenantStatus.Suspended);

        foreach (var nonAdmin in new[] { "HRManager", "LogisticsManager", "CustomerManager", "Customer", "Driver" })
        {
            using var client = Client(factory, nonAdmin);
            (await client.PostAsJsonAsync("/api/system/v1/Tenants", new { name = "X", slug = "x" })).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            (await client.GetAsync("/api/system/v1/Governance/hubs")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            (await client.GetAsync("/api/system/v1/Governance/collaborators")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            (await client.GetAsync("/api/system/v1/Governance/customers")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
            (await client.GetAsync("/api/user-access/v1/Accounts")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        }

        using var anonymous = factory.CreateClient();
        (await anonymous.GetAsync("/api/system/v1/Governance/hubs")).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await anonymous.GetAsync("/api/user-access/v1/Accounts")).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_remains_barred_from_business_operations_while_having_governance_access()
    {
        await using var factory = Factory();
        using var admin = Client(factory, "Administrator");

        (await admin.GetAsync("/api/shipping/v1/Shipments")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await admin.GetAsync("/api/human-resources/v1/Collaborators")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await admin.GetAsync("/api/customers/v1/me?userId=" + Guid.NewGuid())).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await admin.GetAsync("/api/ordering/v1/Orders")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
}
