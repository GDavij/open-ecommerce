using Core.API.Storefront;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Core.API.Security;
using Core.Modules.Shared.Domain.Constants;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

public class WorkspaceProfileSecurityTests
{
    private static readonly (string Role, string Endpoint)[] Workspaces = {
        ("Administrator", "/api/system/v1/Tenants"), ("Executive", "/api/dashboard/v1/Overview"),
        ("FinanceManager", "/api/finance/v1/FinanceBudgets"), ("LogisticsManager", "/api/shipping/v1/Shipments"),
        ("Driver", "/api/shipping/v1/Manifests"), ("StockManager", "/api/stock/v1/Catalog"),
        ("HRManager", "/api/showcase/v1/staff"), ("CustomerManager", "/api/ordering/v1/Orders"),
        ("FiscalManager", "/api/invoicing/v1/FiscalInvoices"), ("Customer", "/api/storefront/v1/Catalog"),
        ("BillingManager", "/api/saas/v1/Subscriptions/plans"), ("Developer", "/api/developer/v1/ApiKeys"),
        ("Auditor", "/api/audit/v1/AuditLogs")
    };

    private static WebApplicationFactory<Program> Factory() => new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        builder.ConfigureTestServices(services => {
            services.AddAuthentication(options => {
                options.DefaultAuthenticateScheme = ProfileTestAuthHandler.Scheme;
                options.DefaultChallengeScheme = ProfileTestAuthHandler.Scheme;
                options.DefaultForbidScheme = ProfileTestAuthHandler.Scheme;
            }).AddScheme<AuthenticationSchemeOptions, ProfileTestAuthHandler>(ProfileTestAuthHandler.Scheme, _ => { });
        }));

    private static HttpClient Client(WebApplicationFactory<Program> factory, string role, Guid? courier = null, string email = "customer@example.invalid")
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", role);
        if (courier.HasValue) client.DefaultRequestHeaders.Add("X-Test-Courier", courier.Value.ToString());
        client.DefaultRequestHeaders.Add("X-Test-Email", email);
        return client;
    }

    [Fact]
    public async Task Session_describes_only_the_authenticated_account_and_grants_no_other_workspace()
    {
        await using var factory = Factory();
        foreach (var actor in Workspaces)
        {
            using var client = Client(factory, actor.Role);
            client.DefaultRequestHeaders.Add("X-Role", "Administrator");
            var response = await client.GetAsync("/api/system/v1/Session");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);
            response.Headers.CacheControl?.NoStore.ShouldBeTrue();
            var account = await response.Content.ReadFromJsonAsync<JsonElement>();
            account.GetProperty("subject").GetString().ShouldBe("synthetic-profile");
            account.GetProperty("roles").EnumerateArray().Select(r => r.GetString()).ShouldBe(new[] { actor.Role });
            if (actor.Role != "Administrator")
                (await client.GetAsync("/api/system/v1/Tenants")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        }
        using var anonymous = factory.CreateClient();
        var specification = await anonymous.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        specification.GetProperty("paths").TryGetProperty("/api/system/v1/Session", out _).ShouldBeTrue();
        (await anonymous.GetAsync("/api/system/v1/Session")).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        using var unmapped = Client(factory, "UnmappedRole");
        var unknown = await unmapped.GetFromJsonAsync<JsonElement>("/api/system/v1/Session");
        unknown.GetProperty("roles").GetArrayLength().ShouldBe(0);
        (await unmapped.GetAsync("/api/shipping/v1/Shipments")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Every_profile_can_read_its_workspace_and_cannot_read_unrelated_workspaces()
    {
        await using var factory = Factory();
        foreach (var actor in Workspaces)
        {
            using var client = Client(factory, actor.Role);
            foreach (var target in Workspaces)
            {
                var sharedShipping = actor.Role is "LogisticsManager" or "Driver" && target.Role is "LogisticsManager" or "Driver";
                var salesCatalog = actor.Role == "CustomerManager" && target.Role == "StockManager";
                var response = await client.GetAsync(target.Endpoint);
                response.StatusCode.ShouldBe(actor.Role == target.Role || sharedShipping || salesCatalog ? HttpStatusCode.OK : HttpStatusCode.Forbidden,
                    $"{actor.Role} -> {target.Endpoint}");
            }
        }
    }

    [Fact]
    public void Administrator_business_scopes_and_legacy_unauthenticated_principals_cannot_bypass_boundaries()
    {
        var admin = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "Administrator"), new Claim("scope", AuthPolicies.ShippingManage) }, "test"));
        WorkspaceAccessRules.AllowsPolicy(admin, AuthPolicies.ShippingManage).ShouldBeFalse();
        var http = new DefaultHttpContext(); http.Request.Path = "/api/human-resources/v1/Collaborators";
        WorkspaceAccessRules.Boundary(new ClaimsPrincipal(new ClaimsIdentity()), http).ShouldBeFalse();
        http.Request.Path = "/api/user-access/v1/Clients/Session"; http.Request.Method = "POST";
        WorkspaceAccessRules.Boundary(new ClaimsPrincipal(new ClaimsIdentity()), http).ShouldBeTrue();
        var reader = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("scope", AuthPolicies.StockRead) }, "service"));
        http.Request.Path = "/api/stock/v1/Suppliers";
        WorkspaceAccessRules.Boundary(reader, http).ShouldBeFalse();
    }

    [Fact]
    public async Task Driver_reads_only_issuer_assigned_parcels_without_recipient_PIN_and_cannot_override_identity()
    {
        await using var factory = Factory();
        var courier = Guid.NewGuid(); var otherCourier = Guid.NewGuid();
        using var logistics = Client(factory, "LogisticsManager");
        async Task<JsonElement> Dispatch(Guid assigned)
        {
            var response = await logistics.PostAsJsonAsync("/api/shipping/v1/Shipments", new {
                orderId = Guid.NewGuid(), courierId = assigned, carrierName = "Synthetic profile test", street = "Synthetic Street", number = "1",
                neighborhood = "Test", city = "Sao Paulo", state = "SP", postalCode = "00000000"
            });
            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            return (await response.Content.ReadFromJsonAsync<JsonElement>()).Clone();
        }
        var own = await Dispatch(courier); var other = await Dispatch(otherCourier);
        using var driver = Client(factory, "Driver", courier);
        var items = await driver.GetFromJsonAsync<JsonElement>("/api/shipping/v1/Shipments");
        items.EnumerateArray().ShouldAllBe(s => s.GetProperty("courierId").GetGuid() == courier && s.GetProperty("deliveryVerificationCode").GetString() == "");
        items.EnumerateArray().ShouldContain(s => s.GetProperty("id").GetGuid() == own.GetProperty("id").GetGuid());
        var tracking = await driver.GetFromJsonAsync<JsonElement>("/api/shipping/v1/Shipments/" + own.GetProperty("trackingNumber").GetString());
        tracking.GetProperty("deliveryVerificationCode").GetString().ShouldBe("");
        (await driver.GetAsync("/api/shipping/v1/Shipments/" + other.GetProperty("trackingNumber").GetString())).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var otherId = other.GetProperty("id").GetGuid();
        (await driver.PostAsJsonAsync($"/api/shipping/v1/Shipments/{otherId}/waypoints", new { shipmentId = otherId, latitude = -23.5, longitude = -46.6 })).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await driver.PostAsJsonAsync($"/api/shipping/v1/Shipments/{otherId}/deliver", new { shipmentId = otherId, verificationCode = "000000" })).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var ownId = own.GetProperty("id").GetGuid();
        (await driver.PostAsJsonAsync($"/api/shipping/v1/Shipments/{ownId}/waypoints", new { shipmentId = otherId, latitude = -23.5, longitude = -46.6 })).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        async Task<Guid> Manifest(Guid assigned, Guid parcel)
        {
            var response = await logistics.PostAsJsonAsync("/api/shipping/v1/Manifests", new { courierId = assigned, shipmentIds = new[] { parcel } });
            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        }
        var ownManifest = await Manifest(courier, ownId); var otherManifest = await Manifest(otherCourier, otherId);
        var manifests = await driver.GetFromJsonAsync<JsonElement>("/api/shipping/v1/Manifests?courierId="+otherCourier);
        manifests.EnumerateArray().ShouldAllBe(m => m.GetProperty("courierId").GetGuid() == courier);
        manifests.EnumerateArray().ShouldContain(m => m.GetProperty("id").GetGuid() == ownManifest);
        (await driver.GetAsync("/api/shipping/v1/Manifests/"+otherManifest)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await driver.PostAsync($"/api/shipping/v1/Manifests/{otherManifest}/stops/{otherId}/complete", null)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await driver.PostAsync($"/api/shipping/v1/Manifests/{ownManifest}/stops/{ownId}/complete", null)).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        using var unlinked = Client(factory, "Driver");
        var empty = await unlinked.GetFromJsonAsync<JsonElement>("/api/shipping/v1/Shipments"); empty.GetArrayLength().ShouldBe(0);
        (await unlinked.GetAsync("/api/shipping/v1/Shipments/"+own.GetProperty("trackingNumber").GetString())).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await driver.PostAsJsonAsync("/api/shipping/v1/Shipments", new {})).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Customer_tracking_checks_the_order_owner_before_returning_recipient_details()
    {
        const string owner = "recipient@example.invalid";
        var probe = new OwnedOrderProbe(StorefrontCheckoutOrchestrator.CustomerIdFor(owner));
        await using var factory = Factory().WithWebHostBuilder(builder => builder.ConfigureTestServices(services => {
            services.RemoveAll<IGetOrderByIdQueryHandler>(); services.AddSingleton<IGetOrderByIdQueryHandler>(probe);
        }));
        using var logistics = Client(factory, "LogisticsManager");
        var dispatched = await logistics.PostAsJsonAsync("/api/shipping/v1/Shipments", new {
            orderId = Guid.NewGuid(), carrierName = "Synthetic ownership check", street = "Synthetic Street", number = "1",
            neighborhood = "Test", city = "Sao Paulo", state = "SP", postalCode = "00000000"
        });
        dispatched.StatusCode.ShouldBe(HttpStatusCode.Created);
        var shipment = await dispatched.Content.ReadFromJsonAsync<JsonElement>();
        var endpoint = "/api/storefront/v1/Tracking/" + shipment.GetProperty("trackingNumber").GetString();
        using var customer = Client(factory, "Customer", email:owner);
        var own = await customer.GetAsync(endpoint); own.StatusCode.ShouldBe(HttpStatusCode.OK);
        var tracking = await own.Content.ReadFromJsonAsync<JsonElement>();
        tracking.GetProperty("deliveryVerificationCode").GetString().ShouldBe(shipment.GetProperty("deliveryVerificationCode").GetString());
        using var stranger = Client(factory, "Customer", email:"stranger@example.invalid");
        (await stranger.GetAsync(endpoint)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await stranger.GetAsync(endpoint+"-missing")).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private sealed class OwnedOrderProbe(Guid owner) : IGetOrderByIdQueryHandler
    {
        public Task<OrderResponse> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken) =>
            Task.FromResult(new OrderResponse { Id = request.OrderId, CustomerId = owner });
    }

    [Fact]
    public async Task Customer_catalog_is_filtered_and_checkout_cannot_impersonate_another_email()
    {
        await using var factory = Factory(); using var customer = Client(factory, "Customer");
        var catalog = await customer.GetFromJsonAsync<JsonElement>("/api/storefront/v1/Catalog");
        foreach(var item in catalog.GetProperty("products").EnumerateArray()) {
            item.TryGetProperty("supplier", out _).ShouldBeFalse(); item.TryGetProperty("reservedStock", out _).ShouldBeFalse();
        }
        (await customer.PostAsJsonAsync("/api/storefront/v1/Checkout", new { customerEmail = "someone-else@example.invalid" })).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await customer.GetAsync("/api/shipping/v1/Shipments")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
}

// Test assembly only: these headers are never registered or accepted by the application.
public sealed class ProfileTestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public new const string Scheme = "WorkspaceProfileTest";
    public ProfileTestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder) : base(options, logger, encoder) { }
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var role = Request.Headers["X-Test-Role"].ToString();
        if (string.IsNullOrEmpty(role)) return Task.FromResult(AuthenticateResult.NoResult());
        var claims = new List<Claim> { new(ClaimTypes.Role, role), new(ClaimTypes.NameIdentifier, "synthetic-profile"), new("email", Request.Headers["X-Test-Email"].ToString()) };
        if (Request.Headers.TryGetValue("X-Test-Courier", out var courier)) claims.Add(new Claim("courier_id", courier.ToString()));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme)), Scheme)));
    }
}
