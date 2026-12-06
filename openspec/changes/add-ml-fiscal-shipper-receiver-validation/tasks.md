# Tasks: Add ML Fiscal Shipper-Receiver Validation & Simulation Engine

- [x] 1. Domain Models & Contracts <!-- id: 1 -->
  - [x] Add `ShipperDeclaration`, `ReceiverDeclaration`, and `DeclaredFiscalItem` in `Core.Modules.Invoicing.Domain.Models` <!-- id: 1.1 -->
  - [x] Add `MlFiscalValidationResult` and `SimulatedFiscalInvoiceResponse` in `Core.Modules.Invoicing.Domain.Models` <!-- id: 1.2 -->
  - [x] Add `ShipperReceiverFiscalValidation` entity in `Core.Modules.Invoicing.Domain.Entities` <!-- id: 1.3 -->
  - [x] Add `IMlFiscalValidationService` interface in `Core.Modules.Invoicing.Domain.Contracts.Services` <!-- id: 1.4 -->

- [x] 2. Application & Services <!-- id: 2 -->
  - [x] Implement `MlFiscalValidationService` with NCM taxonomy matching, jurisdiction cross-checks, and consistency scoring <!-- id: 2.1 -->
  - [x] Add `SimulateFiscalInvoiceGenerationCommand`, `ValidateShipperReceiverCommand`, and handlers <!-- id: 2.2 -->
  - [x] Add FluentValidation validators <!-- id: 2.3 -->
  - [x] Add `DbSet<ShipperReceiverFiscalValidation>` to `InvoicingContext` and `IInvoicingContext` <!-- id: 2.4 -->
  - [x] Register service in `DependencyInjection.cs` <!-- id: 2.5 -->
  - [x] Add endpoints to `FiscalInvoicesController` <!-- id: 2.6 -->

- [x] 3. Messaging & Audit Ledger <!-- id: 3 -->
  - [x] Add `ShipperReceiverFiscalValidatedIntegrationEvent` in `Core.Modules.Shared` <!-- id: 3.1 -->
  - [x] Add consumer in `Core.Modules.Audit` for immutable audit logging <!-- id: 3.2 -->

- [x] 4. Verification & Testing <!-- id: 4 -->
  - [x] Add unit tests in `Core.Modules.Invoicing.Tests` <!-- id: 4.1 -->
  - [x] Add E2E journey test in `Core.Integration.Tests` <!-- id: 4.2 -->
  - [x] Verify `Core.Architecture.Tests` passes <!-- id: 4.3 -->
  - [x] Run full `dotnet test` suite <!-- id: 4.4 -->

- [x] 5. Frontend Flutter Cockpit <!-- id: 5 -->
  - [x] Create `fiscal_simulation_model.dart` in `apps/open_ecommerce_front` <!-- id: 5.1 -->
  - [x] Add API methods to `ApiClient` <!-- id: 5.2 -->
  - [x] Create `SimulateFiscalDialog` component <!-- id: 5.3 -->
  - [x] Connect into `InvoicesScreen` <!-- id: 5.4 -->
  - [x] Add Flutter tests and run `flutter test` <!-- id: 5.5 -->

- [x] 6. Documentation & Sync <!-- id: 6 -->
  - [x] Regenerate `openapi.json` for Bruno and docs <!-- id: 6.1 -->
  - [x] Check vault index & harness sync <!-- id: 6.2 -->
