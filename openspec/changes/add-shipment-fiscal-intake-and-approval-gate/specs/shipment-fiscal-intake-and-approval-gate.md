# Specification: Shipment Fiscal Intake & Approval Gate

## 1. Domain Entities & Enums
- **`FiscalIntakeStatus`**:
  - `Pending = 0`: Parcel created or waiting for physical document scan.
  - `Verified = 1`: Optical extraction succeeded and SEFAZ / CNPJ / Tax rules passed. Ready for dispatch.
  - `FiscalHold = 2`: Optical extraction failed or discrepancy detected. Parcel is held at induction dock.
- **`Shipment`**:
  - Adds `FiscalAccessKey` (string, max 44).
  - Adds `FiscalIntakeStatus` (`FiscalIntakeStatus`).
  - Adds `FiscalIntakeNotes` (string?).
  - Adds `FiscalIntakeVerifiedAt` (DateTime?).
  - Enforces `Dispatch(...)`: If `FiscalIntakeStatus == FiscalIntakeStatus.FiscalHold`, throws `InvalidOperationException`.

## 2. Cross-Module Communication & Wolverine
- `Core.Modules.Shipping` does NOT directly reference `Core.Modules.Invoicing`.
- Shipping dispatches `AnalyzeFiscalDocumentCommand` over Wolverine (`_bus.InvokeAsync<StandaloneDocumentAnalysisResponse>`), which routes to `Core.Modules.Invoicing.Application.Handlers.FiscalAuditHandler`.
- Shipping handler evaluates the analysis result:
  - If valid: calls `shipment.ApproveFiscalIntake(...)`, saves changes, and publishes `ShipmentFiscalIntakeApprovedIntegrationEvent`.
  - If invalid: calls `shipment.RejectFiscalIntake(...)`, saves changes.

## 3. Endpoints & API Contract
- `POST /api/shipping/v1/Shipments/{id}/fiscal-intake`:
  - Request body: `{ "danfeDocumentContent": "...", "providerName": "AwsTextract" }`
  - Response 200: `ShipmentFiscalIntakeResponse` (`ShipmentId`, `FiscalAccessKey`, `Status`, `IsApproved`, `Notes`, `VerifiedAt`).
  - Response 400/404: standard ProblemDetails.

## 4. Verification Requirements
- All tests in `Core.Modules.Shipping.Tests` must pass.
- `Core.Architecture.Tests` must verify no forbidden module dependencies.
- Full `dotnet test` and `flutter test` must pass 100%.
