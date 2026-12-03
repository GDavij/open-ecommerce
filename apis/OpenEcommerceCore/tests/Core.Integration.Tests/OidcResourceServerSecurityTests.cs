using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

public class OidcResourceServerSecurityTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public OidcResourceServerSecurityTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/api/stock/v1/Suppliers")]
    [InlineData("/api/stock/v1/RestockOrders")]
    [InlineData("/api/human-resources/v1/Collaborators")]
    [InlineData("/api/ordering/v1/Orders")]
    [InlineData("/api/finance/v1/FinanceBudgets")]
    [InlineData("/api/invoicing/v1/FiscalInvoices")]
    [InlineData("/api/shipping/v1/Shipments")]
    [InlineData("/api/customers/v1")]
    [InlineData("/api/audit/v1/AuditLogs")]
    public async Task ProtectedEndpoints_WithoutAuthorizationHeader_ReturnsUnauthorized(string endpoint)
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync(endpoint);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData(AuthPolicies.StockManage)]
    [InlineData(AuthPolicies.StockRead)]
    [InlineData(AuthPolicies.HumanResourcesManage)]
    [InlineData(AuthPolicies.CustomersManage)]
    [InlineData(AuthPolicies.OrderingCheckout)]
    [InlineData(AuthPolicies.FinanceAuthorize)]
    [InlineData(AuthPolicies.AuditRead)]
    public async Task AuthorizationPolicies_AreRegisteredInPolicyProvider(string policyName)
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var policyProvider = scope.ServiceProvider.GetRequiredService<IAuthorizationPolicyProvider>();

        // Act
        var policy = await policyProvider.GetPolicyAsync(policyName);

        // Assert
        policy.ShouldNotBeNull();
    }

    [Theory]
    [InlineData(AuthPolicies.ShippingManage)]
    [InlineData(AuthPolicies.ShippingDeliver)]
    [InlineData(AuthPolicies.InvoicingManage)]
    [InlineData(AuthPolicies.PlatformOperate)]
    public async Task ModulePolicies_AreRegisteredInPolicyProvider(string policyName)
    {
        using var scope = _factory.Services.CreateScope();
        var policyProvider = scope.ServiceProvider.GetRequiredService<IAuthorizationPolicyProvider>();

        var policy = await policyProvider.GetPolicyAsync(policyName);

        policy.ShouldNotBeNull();
    }

    [Fact]
    public async Task DatabaseReset_WithoutAuthorizationHeader_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsync("/api/system/v1/Database/reset", new StringContent(string.Empty));

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("/api/showcase/v1/staff")]
    [InlineData("/api/saas/v1/Subscriptions/plans")]
    [InlineData("/api/developer/v1/ApiKeys")]
    [InlineData("/api/system/v1/Tenants")]
    [InlineData("/api/stock/v1/Catalog")]
    public async Task SensitiveMinimalApis_WithoutAuthorizationHeader_ReturnsUnauthorized(string endpoint)
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(endpoint);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task DevelopmentToken_CallsAProtectedShowcaseRoute()
    {
        var client = _factory.CreateClient();
        var tokenResponse = await client.GetAsync("/api/system/v1/dev-token");
        tokenResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var document = JsonDocument.Parse(await tokenResponse.Content.ReadAsStringAsync());
        var token = document.RootElement.GetProperty("token").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.GetAsync("/api/showcase/v1/staff");

        response.StatusCode.ShouldNotBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ShippingQuote_RequiresCustomerAuthentication()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsync(
            "/api/storefront/v1/ShippingQuote",
            new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
