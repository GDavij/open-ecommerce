## Why
Production-grade enterprise platforms require end-to-end distributed tracing, metrics exposition, and self-documenting APIs. Introducing OpenTelemetry enables trace correlation across database, HTTP, and messaging boundaries (compatible with Jaeger and Tempo), Prometheus metrics exposition at `/metrics` supports operational dashboards, and comprehensive C# XML documentation comments enrich Swagger UI and Bruno API Client imports.

## What Changes
- Add OpenTelemetry .NET 10 packages (`OpenTelemetry`, `OpenTelemetry.Exporter.OpenTelemetryProtocol`, `OpenTelemetry.Exporter.Prometheus.AspNetCore`, `OpenTelemetry.Extensions.Hosting`, `OpenTelemetry.Instrumentation.AspNetCore`, `OpenTelemetry.Instrumentation.Http`, `OpenTelemetry.Instrumentation.EntityFrameworkCore`, `Npgsql.OpenTelemetry`).
- Configure OpenTelemetry tracing with OTLP export, EF Core / Npgsql database query tracing, and Wolverine message ActivitySource.
- Expose Prometheus scraping endpoint at `/metrics` and health check at `/healthz`.
- Add local Jaeger (v1.60+) and Prometheus (v3.0.0+) services to `docker-compose.yml` with automated scrape configuration.
- Add structured C# XML doc comments (`/// <summary>`, `/// <param>`, `/// <response>`) across all 22 API controllers and 53 endpoints.
- Add automated integration tests in `Core.Integration.Tests` validating `/metrics` and `/healthz`.
- Re-generate `bruno/openapi.json` and `docs/openapi/openapi.json` with embedded XML documentation descriptions.

## Capabilities
### New Capabilities
- `observability-and-telemetry`: OpenTelemetry tracing, OTLP export, Prometheus metrics endpoint `/metrics`, health probe `/healthz`, Jaeger and Prometheus docker containers.
- `api-xml-documentation`: C# XML documentation comments across all endpoints, automatically embedded into Swagger and OpenAPI specs for Bruno API Client.

### Modified Capabilities
- `platform-runtime`: Docker compose stack includes Jaeger and Prometheus containers; API startup bootstraps OpenTelemetry.

## Impact
- `Core.API/Core.API.csproj`, `Program.cs`, `docker-compose.yml`, `infra/prometheus/prometheus.yml`.
- All 22 controller files across `Stock`, `UserAccess`, `HumanResources`, `Customers`, `Ordering`, `Finance`, `Audit`.
- `Core.Integration.Tests/ObservabilityIntegrationTests.cs`.
- `bruno/openapi.json` and `docs/openapi/openapi.json`.
