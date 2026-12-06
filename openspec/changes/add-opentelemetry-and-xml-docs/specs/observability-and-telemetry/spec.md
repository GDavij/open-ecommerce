# observability-and-telemetry Specification

## Purpose
Specification of distributed tracing, system metrics, health probes, and enterprise observability for the Open Ecommerce platform using standard OpenTelemetry and OTLP.

## Requirements

### Requirement: OpenTelemetry Distributed Tracing
The system SHALL instrument ASP.NET Core request pipelines, outgoing HTTP clients, Entity Framework Core queries, PostgreSQL database driver calls, and Wolverine messaging with OpenTelemetry distributed tracing.

#### Scenario: Distributed Trace Propagation and OTLP Export
- **WHEN** an HTTP request or Wolverine message execution occurs
- **THEN** an `Activity` span is created containing trace ID, span ID, route metadata, and status
- **AND** the span is exported via OTLP (gRPC/HTTP) to the configured OTLP collector endpoint (e.g. Jaeger or Grafana Tempo at port `4317`/`4318`)

### Requirement: Prometheus Metrics Exposition
The system SHALL expose an HTTP scraping endpoint at `/metrics` conforming to the Prometheus exposition format.

#### Scenario: Prometheus Scraping
- **WHEN** `GET /metrics` is requested
- **THEN** HTTP 200 OK is returned
- **AND** the response body contains standard Prometheus text exposition metrics (ASP.NET Core request rates, durations, memory counters, Wolverine message dispatch statistics)

### Requirement: Service Health Probe
The system SHALL expose a lightweight HTTP health probe at `/healthz` for container orchestrators and load balancers.

#### Scenario: Health Check Query
- **WHEN** `GET /healthz` is requested
- **THEN** HTTP 200 OK is returned with JSON body `{ "status": "Healthy", "service": "open-ecommerce-core-api", "timestamp": "..." }`

### Requirement: Local Observability Environment
The project SHALL include standard Docker Compose definitions for local Jaeger (v1.60+ with native OTLP receiver) and Prometheus (v3.0.0+) scrapers.

#### Scenario: Compose Stack Launch
- **WHEN** `docker compose up` is executed
- **THEN** Jaeger UI is accessible at `http://localhost:16686`
- **AND** Prometheus UI and metrics scraper are accessible at `http://localhost:9090`
