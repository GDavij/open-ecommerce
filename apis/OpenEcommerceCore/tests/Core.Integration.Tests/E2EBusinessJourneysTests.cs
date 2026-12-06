using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Core.Modules.Shared.Domain.Constants;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

/// <summary>
/// End-to-End (E2E) integration test journeys across the modular monolith HTTP API.
/// Validates health readiness, security perimeters, input validation pipelines,
/// and cross-module boundary contracts.
/// </summary>
public class E2EBusinessJourneysTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public E2EBusinessJourneysTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private HttpClient CreateStaffClient()
    {
        var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication()
                    .AddScheme<AuthenticationSchemeOptions, StaffTestAuthHandler>(StaffTestAuthHandler.SchemeName, _ => { });
                services.PostConfigure<AuthenticationOptions>(options =>
                {
                    options.DefaultAuthenticateScheme = StaffTestAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = StaffTestAuthHandler.SchemeName;
                });
            });
        });

        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", StaffTestAuthHandler.Token);
        return client;
    }

    [Fact]
    public async Task Journey1_PlatformReadinessAndObservability_PassesE2E()
    {
        // Arrange
        var client = _factory.CreateClient();

        // 1. Health check
        var healthResponse = await client.GetAsync("/healthz");
        healthResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var healthBody = await healthResponse.Content.ReadAsStringAsync();
        healthBody.ShouldContain("Healthy");

        // 2. Metrics exposition
        var metricsResponse = await client.GetAsync("/metrics");
        metricsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        // 3. OpenAPI Documentation
        var swaggerResponse = await client.GetAsync("/swagger/v1/swagger.json");
        swaggerResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var swaggerBody = await swaggerResponse.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(swaggerBody);
        doc.RootElement.GetProperty("paths").EnumerateObject().ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("/api/stock/v1/Products")]
    [InlineData("/api/stock/v1/Brands")]
    [InlineData("/api/stock/v1/Suppliers")]
    [InlineData("/api/stock/v1/RestockOrders")]
    [InlineData("/api/human-resources/v1/Collaborators")]
    public async Task Journey2_ZeroTrustSecurityPerimeter_BlocksUnauthorizedRequests_E2E(string protectedRoute)
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act - Request without token
        var anonymousResponse = await client.GetAsync(protectedRoute);

        // Assert
        anonymousResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);

        // Act - Request with malformed bearer
        var requestWithBadHeader = new HttpRequestMessage(HttpMethod.Get, protectedRoute);
        requestWithBadHeader.Headers.Add("Authorization", "InvalidHeaderFormat");
        var badHeaderResponse = await client.SendAsync(requestWithBadHeader);

        // Assert
        badHeaderResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Journey3_ShipmentDispatchValidation_RejectsInvalidPayload_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var emptyPayload = new StringContent("{}", Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/api/shipping/v1/Shipments", emptyPayload);

        // Assert - FluentValidation intercepts before hitting any database
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var responseBody = await response.Content.ReadAsStringAsync();
        responseBody.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Journey4_FiscalInvoiceValidation_RejectsEmptyIssuance_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var emptyPayload = new StringContent("{}", Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/api/invoicing/v1/FiscalInvoices", emptyPayload);

        // Assert - FluentValidation rejects missing origin/destination/items
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var responseBody = await response.Content.ReadAsStringAsync();
        responseBody.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Journey5_CourierDeliveryConfirmation_RejectsMissingPin_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var shipmentId = Guid.NewGuid();
        var invalidDeliveryPayload = new StringContent(
            JsonSerializer.Serialize(new { shipmentId = shipmentId, verificationCode = "", deliveryNotes = "Left at door" }),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await client.PostAsync($"/api/shipping/v1/Shipments/{shipmentId}/deliver", invalidDeliveryPayload);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Journey6_FiscalDocumentIntelligence_AnalyzeStandaloneDANFE_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var nfeAccessKey = "35261112345678000195550010000010421008251582";
        var payload = new StringContent(
            JsonSerializer.Serialize(new
            {
                documentContent = $"DANFE NOTA FISCAL CHAVE: {nfeAccessKey} TOTAL: R$ 500,00 ICMS: R$ 60,00",
                providerName = "QaMock"
            }),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await client.PostAsync("/api/invoicing/v1/FiscalInvoices/analyze-document", payload);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.ShouldContain(nfeAccessKey);
        content.ShouldContain("QaMock");
    }

    [Fact]
    public async Task Journey7_FiscalDocumentAudit_RejectsEmptyInvoiceId_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var emptyId = Guid.Empty;
        var payload = new StringContent("{}", Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync($"/api/invoicing/v1/FiscalInvoices/{emptyId}/audit", payload);

        // Assert - FluentValidation intercepts empty Guid before hitting database
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.ShouldContain("FiscalInvoiceId is required");
    }

    [Fact]
    public async Task Journey8_FiscalDocumentIntelligence_RejectsEmptyDocumentContent_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var payload = new StringContent(
            JsonSerializer.Serialize(new { documentContent = "" }),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await client.PostAsync("/api/invoicing/v1/FiscalInvoices/analyze-document", payload);

        // Assert - FluentValidation rejects empty document content
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.ShouldContain("DocumentContent cannot be empty");
    }

    [Fact]
    public async Task Journey9_MlFiscalValidation_ValidatesDeclarations_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var requestPayload = new
        {
            shipper = new
            {
                shipperTaxId = "12345678000195",
                companyName = "Logistics Hub SP",
                originState = "SP",
                originCity = "São Paulo",
                originPostalCode = "01310-100",
                declaredItems = new[]
                {
                    new
                    {
                        productId = Guid.NewGuid(),
                        productName = "Mechanical Keyboard",
                        ncm = "8471.60.52",
                        quantity = 1,
                        unitPrice = 450.0,
                        totalPrice = 450.0,
                        weightKg = 1.5
                    }
                },
                totalDeclaredValue = 450.0,
                declaredGrossWeightKg = 1.5,
                declaredCfop = "6102"
            },
            receiver = new
            {
                receiverTaxId = "12345678901",
                customerName = "Gabriel Ferreira",
                destinationState = "RJ",
                destinationCity = "Rio de Janeiro",
                destinationPostalCode = "22041-001",
                destinationAddress = "Av Atlantica",
                isFinalConsumer = true,
                isTaxContributor = false
            }
        };

        var payload = new StringContent(
            JsonSerializer.Serialize(requestPayload),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await client.PostAsync("/api/invoicing/v1/FiscalInvoices/validate-shipper-receiver", payload);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.ShouldContain("consistencyScore");
        content.ShouldContain("recommendedCfop");
    }

    [Fact]
    public async Task Journey10_SimulatedFiscalGeneration_RejectsMissingShipper_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var emptyPayload = new StringContent("{}", Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/api/invoicing/v1/FiscalInvoices/simulate-generation", emptyPayload);

        // Assert - FluentValidation rejects empty payload
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Journey11_ShipmentFiscalIntakeValidation_RejectsEmptyPayload_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var shipmentId = Guid.NewGuid();
        var emptyPayload = new StringContent("{}", Encoding.UTF8, "application/json");

        // Act - Submit empty payload to fiscal-intake endpoint
        var response = await client.PostAsync($"/api/shipping/v1/Shipments/{shipmentId}/fiscal-intake", emptyPayload);

        // Assert - FluentValidation intercepts before hitting any database
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.ShouldContain("DanfeDocumentContent");
    }

    [Fact]
    public async Task Journey12_DeliveryExceptionsValidation_RejectsEmptyPayload_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var shipmentId = Guid.NewGuid();
        var emptyPayload = new StringContent("{}", Encoding.UTF8, "application/json");

        // Act - Submit empty payload to failure endpoint
        var response = await client.PostAsync($"/api/shipping/v1/Shipments/{shipmentId}/failure", emptyPayload);

        // Assert - FluentValidation intercepts
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.ShouldContain("Reason");
    }

    [Fact]
    public async Task Journey13_DeliveryManifestsValidation_RejectsEmptyPayload_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var emptyPayload = new StringContent("{}", Encoding.UTF8, "application/json");

        // Act - Submit empty payload to manifests endpoint
        var response = await client.PostAsync("/api/shipping/v1/Manifests", emptyPayload);

        // Assert - FluentValidation intercepts
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var content = await response.Content.ReadAsStringAsync();
        content.ShouldContain("CourierId");
    }

    [Fact]
    public async Task Journey14_StandaloneFiscalDocumentAnalysis_ExtractsAndValidatesDanfe_E2E()
    {
        // Arrange
        var client = CreateStaffClient();
        var requestPayload = new
        {
            DocumentContent = @"DANFE DOCUMENTO AUXILIAR DA NOTA FISCAL ELETRONICA
CHAVE DE ACESSO: 35261112345678000195550010000010421008251588
EMITENTE CNPJ: 12.345.678/0001-95
DESTINATARIO CNPJ: 98.765.432/0001-10
VALOR TOTAL: R$ 4.998,00
VALOR ICMS: R$ 599,76
VALOR PIS: R$ 82,47
VALOR COFINS: R$ 379,85",
            ProviderName = "QaMock"
        };
        var content = new StringContent(JsonSerializer.Serialize(requestPayload), Encoding.UTF8, "application/json");

        // Act - Call live document extraction and SEFAZ Modulo 11 check digit engine
        var response = await client.PostAsync("/api/invoicing/v1/FiscalInvoices/analyze-document", content);

        // Assert - Endpoint executes without DB requirement, validates check digit and returns 200 OK
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var responseBody = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(responseBody);
        var root = jsonDoc.RootElement;

        root.GetProperty("accessKey").GetString().ShouldBe("35261112345678000195550010000010421008251588");
        root.GetProperty("isAccessKeyChecksumValid").GetBoolean().ShouldBeTrue();
        root.GetProperty("totalAmount").GetDecimal().ShouldBe(4998.00m);
        root.GetProperty("confidenceScore").GetDecimal().ShouldBeGreaterThan(0.8m);
    }
}
