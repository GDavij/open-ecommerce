# Change: Add Shipment Fiscal Intake Verification & Approval Gate

## Context & Motivation
Modern e-commerce logistics sorting and cross-docking facilities (such as Mercado Envios Coleta / Cross-docking) require proof of fiscal compliance before any parcel can depart the induction station.
Shippers submit physical DANFE documentation (or captured photos/scans) upon parcel induction. The logistics engine must:
1. Ingest the photo/document.
2. Extract the fiscal values via OCR (AWS Textract integration).
3. Validate Brazilian fiscal business rules (SEFAZ 44-digit Modulo 11 check digit, CNPJ/CPF validity, tax arithmetic balance, and destination cross-check).
4. If valid, approve the intake, stamp the 44-digit Access Key onto the shipment, and unlock the consignment for courier dispatch.
5. If invalid or discrepant, place the shipment on `FiscalHold`, preventing unauthorized parcel movement.

## Scope of Changes
1. **Shipping Domain (`Core.Modules.Shipping`)**:
   - Add `FiscalIntakeStatus` enum (`Pending`, `Verified`, `FiscalHold`).
   - Extend `Shipment` entity with `FiscalAccessKey`, `FiscalIntakeStatus`, `FiscalIntakeNotes`, and `FiscalIntakeVerifiedAt`.
   - Add `ApproveFiscalIntake(...)` and `RejectFiscalIntake(...)` domain methods.
   - Enforce dispatch gate in `Dispatch(...)`: prevents dispatch while under `FiscalHold`.
2. **Commands & Wolverine Handlers**:
   - `VerifyShipmentFiscalIntakeCommand` (`ShipmentId`, `DanfePhotoOrDocumentContent`, `ProviderName`).
   - `VerifyShipmentFiscalIntakeHandler`: Mediates cross-module OCR analysis via Wolverine (`AnalyzeFiscalDocumentCommand`), executes reconciliation rules against the shipment's destination, updates the shipment, and publishes an outbox event.
   - Expose endpoint `POST /api/shipping/v1/Shipments/{id}/fiscal-intake`.
3. **Outbox Messaging & Audit (`Core.Modules.Shared` & `Core.Modules.Audit`)**:
   - `ShipmentFiscalIntakeApprovedIntegrationEvent` and `ShipmentFiscalIntakeApprovedDto`.
   - Consumer in `AuditIntegrationEventConsumers` for compliance trail.
4. **Frontend Cockpit (`apps/open_ecommerce_front`)**:
   - Add fiscal intake verification support to the shipments UI (upload/camera scan simulation dialog).
5. **Testing & Verification**:
   - Unit tests in `Core.Modules.Shipping.Tests`.
   - E2E journey integration test in `Core.Integration.Tests`.
   - Architecture tests passing with zero cross-module coupling.
