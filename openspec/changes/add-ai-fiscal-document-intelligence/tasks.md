# Tasks: Add AI Fiscal Document Intelligence & Audit Reconciliation

- [x] 1. Domain & Entities <!-- id: 1 -->
  - [x] Add `FiscalAuditStatus` enum in `Core.Modules.Invoicing.Domain.Enums` <!-- id: 1.1 -->
  - [x] Add `FiscalAudit` entity in `Core.Modules.Invoicing.Domain.Entities` <!-- id: 1.2 -->
  - [x] Add `IFiscalDocumentIntelligenceService` in `Core.Modules.Invoicing.Domain.Contracts.Services` <!-- id: 1.3 -->
  - [x] Add `ExtractedFiscalDocument` and response models in `Core.Modules.Invoicing.Domain.Models` <!-- id: 1.4 -->

- [x] 2. Application & Infrastructure <!-- id: 2 -->
  - [x] Implement `SimulatedFiscalIntelligenceService` with AWS Textract / Azure Document Intelligence patterns <!-- id: 2.1 -->
  - [x] Add `AuditFiscalDocumentCommand`, `AnalyzeFiscalDocumentCommand`, queries, and handlers <!-- id: 2.2 -->
  - [x] Add FluentValidation validators <!-- id: 2.3 -->
  - [x] Configure EF Core `fiscal_audits` in `InvoicingContext` and `IInvoicingContext` <!-- id: 2.4 -->
  - [x] Register services in `Core.Modules.Invoicing/DependencyInjection.cs` <!-- id: 2.5 -->
  - [x] Add controller endpoints in `FiscalInvoicesController` <!-- id: 2.6 -->

- [x] 3. Messaging & Audit Integration <!-- id: 3 -->
  - [x] Add `FiscalDocumentAuditedIntegrationEvent` in `Core.Modules.Shared` <!-- id: 3.1 -->
  - [x] Add consumer in `Core.Modules.Audit` for immutable compliance logging <!-- id: 3.2 -->

- [x] 4. Verification & Testing <!-- id: 4 -->
  - [x] Add unit tests in `Core.Modules.Invoicing.Tests` <!-- id: 4.1 -->
  - [x] Verify architecture rules in `Core.Architecture.Tests` <!-- id: 4.2 -->
  - [x] Add E2E journey test in `Core.Integration.Tests` <!-- id: 4.3 -->
  - [x] Run `dotnet test` (all tests passing) <!-- id: 4.4 -->

- [x] 5. Frontend Flutter Cockpit <!-- id: 5 -->
  - [x] Create `fiscal_audit_model.dart` <!-- id: 5.1 -->
  - [x] Add API methods to `ApiClient` <!-- id: 5.2 -->
  - [x] Create `FiscalAuditDialog` component <!-- id: 5.3 -->
  - [x] Integrate into `InvoicesScreen` <!-- id: 5.4 -->
  - [x] Add unit & widget tests in Flutter and run `flutter test` <!-- id: 5.5 -->

- [x] 6. Documentation & Sync <!-- id: 6 -->
  - [x] Regenerate `bruno/openapi.json` and `docs/openapi/openapi.json` <!-- id: 6.1 -->
  - [x] Validate vault index & harness sync <!-- id: 6.2 -->
