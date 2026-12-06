## 1. Research & Package Selection
- [x] 1.1 Research OpenTelemetry 1.20.x, Npgsql.OpenTelemetry 10.0.x, and Prometheus AspNetCore exporter compatibility on .NET 10 via Microsoft Docs and NuGet
- [x] 1.2 Add OpenTelemetry packages to `Core.API.csproj` and verify clean restore without downgrades

## 2. Telemetry & Metrics Runtime Setup
- [x] 2.1 Configure `AddOpenTelemetry()` with ASP.NET Core, HttpClient, EF Core, Npgsql, and Wolverine instrumentation
- [x] 2.2 Configure OTLP exporter for Jaeger / OpenTelemetry Collector
- [x] 2.3 Configure Prometheus metrics exporter and map scraping endpoint `/metrics`
- [x] 2.4 Expose lightweight `/healthz` health check endpoint
- [x] 2.5 Add Jaeger and Prometheus containers with scrape config to `docker-compose.yml`

## 3. C# XML Documentation
- [x] 3.1 Document `Core.Modules.Customers` controllers with XML comments
- [x] 3.2 Document `Core.Modules.Ordering` controllers with XML comments
- [x] 3.3 Document `Core.Modules.Finance` controllers with XML comments
- [x] 3.4 Document `Core.Modules.Audit` controllers with XML comments
- [x] 3.5 Document `Core.Modules.Stock` controllers with XML comments
- [x] 3.6 Document `Core.Modules.UserAccess` controllers with XML comments
- [x] 3.7 Document `Core.Modules.HumanResources` controllers with XML comments

## 4. Verification & Sync
- [x] 4.1 Create `ObservabilityIntegrationTests.cs` verifying `/healthz` and `/metrics`
- [x] 4.2 Run full test suite across all 9 test projects (100% pass)
- [x] 4.3 Re-generate `bruno/openapi.json` and `docs/openapi/openapi.json` with embedded XML doc comments
- [x] 4.4 Record Decisions `OE-OBS-001` and `OE-DOC-001` in vault and codebase docs
- [x] 4.5 Record local git commit
