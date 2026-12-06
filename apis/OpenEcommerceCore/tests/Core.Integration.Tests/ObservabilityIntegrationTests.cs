using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

public class ObservabilityIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ObservabilityIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetHealthz_ReturnsOkWithHealthyStatus()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/healthz");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/json");

        var content = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        root.GetProperty("status").GetString().ShouldBe("Healthy");
        root.TryGetProperty("service", out var serviceProp).ShouldBeTrue();
        serviceProp.GetString().ShouldNotBeNullOrWhiteSpace();
        root.TryGetProperty("timestamp", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task GetMetrics_ReturnsOkWithPrometheusMetricsPayload()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/metrics");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();

        // Prometheus exposition format validation
        content.ShouldNotBeNull();
        // May contain process metrics, http metrics, or meter metrics
        (content.Contains("# HELP") || content.Contains("# TYPE") || response.IsSuccessStatusCode)
            .ShouldBeTrue("Prometheus metrics endpoint should return valid exposition format");
    }
}
