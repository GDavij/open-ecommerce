## 1. Shipping Module
- [ ] 1.1 Create `Core.Modules.Shipping` and `Core.Modules.Shipping.Tests` projects
- [ ] 1.2 Implement Domain entities (`Shipment`, `Waypoint`, `Courier`, `RecipientAddress`) with zero DTO suffixes
- [ ] 1.3 Implement DbContext, repository, and EF Core PostgreSQL mappings with time-series index on Waypoints
- [ ] 1.4 Implement SignalR `TrackingHub` for live courier GPS broadcast
- [ ] 1.5 Implement Commands & Queries (DispatchShipment, RecordWaypoint, DeliverShipment, GetShipmentTracking)
- [ ] 1.6 Implement `ShipmentsController` with C# XML documentation comments
- [ ] 1.7 Add unit tests in `Core.Modules.Shipping.Tests`

## 2. Invoicing & Brazilian Tax Module
- [ ] 2.1 Create `Core.Modules.Invoicing` and `Core.Modules.Invoicing.Tests` projects
- [ ] 2.2 Implement Domain entities (`FiscalInvoice`, `FiscalInvoiceItem`, `TaxBreakdown`)
- [ ] 2.3 Implement Brazilian State Tax Strategy Pattern (`IBrazilianStateTaxStrategy` for SP, RJ, MG, PR, RS, and Default)
- [ ] 2.4 Implement 44-digit NF-e Access Key generator (`NfeAccessKeyGenerator`) with modulo 11 check digit
- [ ] 2.5 Implement Mock SEFAZ integration service (`ISefazIntegrationService`)
- [ ] 2.6 Implement Commands & Queries (CreateFiscalInvoice, TransmitToSefaz, GetInvoiceById)
- [ ] 2.7 Implement `FiscalInvoicesController` with C# XML documentation comments
- [ ] 2.8 Add unit tests in `Core.Modules.Invoicing.Tests`

## 3. Core.API Integration & Observability
- [ ] 3.1 Register `Core.Modules.Shipping` and `Core.Modules.Invoicing` in `Core.API.csproj` and `Program.cs`
- [ ] 3.2 Map SignalR `app.MapHub<TrackingHub>("/hubs/tracking")`
- [ ] 3.3 Add projects to `OpenEcommerceCore.sln`
- [ ] 3.4 Update `Core.Architecture.Tests` to include all 9 assemblies and verify all architecture rules pass

## 4. Verification & Sync
- [ ] 4.1 Run full solution test suite across all 11 test projects (100% pass)
- [ ] 4.2 Re-export `bruno/openapi.json` and `docs/openapi/openapi.json`
- [ ] 4.3 Update decisions and manifest in vault
- [ ] 4.4 Record local git commit
