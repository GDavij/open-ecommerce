## Why
To evolve Open Ecommerce into a comprehensive enterprise-grade solution and support physical goods delivery and legal compliance, the platform requires:
1. A **Shipping & Logistics** bounded context (`Core.Modules.Shipping`) to manage parcel fulfillment, courier tracking, GPS waypoint ingestion, and real-time live map broadcasts over SignalR WebSockets.
2. An **Invoicing & Brazilian Fiscal Tax** bounded context (`Core.Modules.Invoicing`) to generate official NF-e (Nota Fiscal Eletrônica) invoices, calculate Brazilian multi-state taxes (ICMS, DIFAL, PIS, COFINS) via the **Strategy Pattern**, and mock digital authorization with SEFAZ.

## What Changes
- Create `Core.Modules.Shipping` and `Core.Modules.Shipping.Tests` with EF Core DbContext, repository, SignalR `TrackingHub`, and Wolverine messaging.
- Create `Core.Modules.Invoicing` and `Core.Modules.Invoicing.Tests` with Strategy Pattern for state taxes (`IBrazilianStateTaxStrategy` for SP, RJ, MG, PR, RS, and Default fallback), 44-digit NF-e key generator, and mock SEFAZ service.
- Add both modules to `OpenEcommerceCore.sln`.
- Wire dependencies and controllers in `Core.API/Program.cs` and map `/hubs/tracking`.
- Extend architecture tests (`Core.Architecture.Tests`) to enforce domain purity and pairwise isolation across 9 modules.
- Add WebApplicationFactory integration tests in `Core.Integration.Tests`.
- Re-generate `bruno/openapi.json` and `docs/openapi/openapi.json`.

## Capabilities
### New Capabilities
- `shipping-and-tracking`: parcel dispatch, tracking code generation, waypoint GPS telemetry ingestion, live SignalR tracking, delivery proof.
- `brazilian-invoicing-and-taxes`: NF-e invoice management, state tax calculation Strategy Pattern (ICMS, DIFAL, PIS, COFINS), 44-digit access key generator, mock SEFAZ authorization.

## Impact
- Solution projects: `Core.Modules.Shipping`, `Core.Modules.Invoicing`, `Core.API`.
- `OpenEcommerceCore.sln`, `docker-compose.yml`, `bruno/openapi.json`, `docs/openapi/openapi.json`.
