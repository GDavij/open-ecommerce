using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

public class SwaggerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SwaggerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetSwaggerJson_ReturnsOkAndValidOpenApiSpecification()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/json");

        var jsonString = await response.Content.ReadAsStringAsync();
        jsonString.ShouldNotBeNullOrWhiteSpace();

        using var jsonDoc = JsonDocument.Parse(jsonString);
        var root = jsonDoc.RootElement;

        // Verify OpenAPI structure
        root.GetProperty("openapi").GetString().ShouldStartWith("3.");
        root.GetProperty("info").GetProperty("title").GetString().ShouldBe("Open Ecommerce Core API");

        // Verify modular paths exist across all modules
        var paths = root.GetProperty("paths");
        paths.TryGetProperty("/api/stock/v1/Products", out _).ShouldBeTrue("Stock Products endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/stock/v1/Brands", out _).ShouldBeTrue("Stock Brands endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/stock/v1/Suppliers", out _).ShouldBeTrue("Stock Suppliers endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/stock/v1/Inventory/Reservations", out _).ShouldBeTrue("Stock Inventory Reservations endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/user-access/v1/Auth/permissions", out _).ShouldBeTrue("UserAccess Auth permissions endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/user-access/v1/Collaborators/Session", out _).ShouldBeTrue("UserAccess Collaborator Session endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/user-access/v1/Clients/Session", out _).ShouldBeTrue("UserAccess Client Session endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/user-access/v1/Clients/Signup", out _).ShouldBeTrue("UserAccess Client Signup endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/human-resources/v1/States", out _).ShouldBeTrue("HumanResources States endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/customers/v1/me", out _).ShouldBeTrue("Customers self-profile endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/customers/v1", out _).ShouldBeTrue("Customers staff search endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/ordering/v1/Cart", out _).ShouldBeTrue("Ordering Cart endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/ordering/v1/Orders/checkout", out _).ShouldBeTrue("Ordering Checkout endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/finance/v1/FinanceInvoices", out _).ShouldBeTrue("Finance Invoices endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/finance/v1/FinanceBudgets", out _).ShouldBeTrue("Finance Budgets endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/stock/v1/RestockOrders", out _).ShouldBeTrue("Stock RestockOrders endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/audit/v1/AuditLogs", out _).ShouldBeTrue("Audit AuditLogs endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/shipping/v1/Shipments", out _).ShouldBeTrue("Shipping Shipments endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/shipping/v1/Shipments/{trackingNumber}/stream", out _).ShouldBeTrue("Shipping SSE stream endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/invoicing/v1/FiscalInvoices", out _).ShouldBeTrue("Invoicing FiscalInvoices endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/invoicing/v1/TaxRates", out _).ShouldBeTrue("Invoicing TaxRates endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/user-access/v1/Accounts", out _).ShouldBeTrue("UserAccess Accounts governance endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/system/v1/Tenants", out _).ShouldBeTrue("System Tenants governance endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/system/v1/Governance/collaborators", out _).ShouldBeTrue("Governance collaborators endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/system/v1/Governance/hubs", out _).ShouldBeTrue("Governance hubs endpoint must be in OpenAPI spec");
        paths.TryGetProperty("/api/system/v1/Governance/customers", out _).ShouldBeTrue("Governance customers endpoint must be in OpenAPI spec");

        // Verify security definitions exist
        var components = root.GetProperty("components");
        components.GetProperty("securitySchemes").TryGetProperty("Bearer", out _).ShouldBeTrue("Bearer security scheme must be configured");

        // Export openapi.json to docs/openapi/ and bruno/ for Bruno API Client import
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, ".git")))
        {
            dir = dir.Parent;
        }
        var repoRoot = dir?.FullName ?? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../../../"));
        var docsDir = Path.Combine(repoRoot, "docs/openapi");
        Directory.CreateDirectory(docsDir);
        await File.WriteAllTextAsync(Path.Combine(docsDir, "openapi.json"), jsonString);

        var brunoDir = Path.Combine(repoRoot, "bruno");
        Directory.CreateDirectory(brunoDir);
        await File.WriteAllTextAsync(Path.Combine(brunoDir, "openapi.json"), jsonString);
    }
}
