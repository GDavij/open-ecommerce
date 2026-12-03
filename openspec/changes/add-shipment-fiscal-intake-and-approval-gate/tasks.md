# Tasks: Add Shipment Fiscal Intake Verification & Approval Gate

- [x] 1. Domain Entities & Models <!-- id: 1 -->
  - [x] Add `FiscalIntakeStatus` enum in `Core.Modules.Shipping.Domain.Enums` <!-- id: 1.1 -->
  - [x] Update `Shipment` entity with fiscal intake properties, `ApproveFiscalIntake`, and `RejectFiscalIntake` <!-- id: 1.2 -->
  - [x] Add `FiscalIntakeResponse` in `Core.Modules.Shipping.Domain.Contracts.Http.Models` <!-- id: 1.3 -->
  - [x] Update `ShippingContext` EF Core mapping <!-- id: 1.4 -->

- [x] 2. Commands, Validators & Wolverine Handlers <!-- id: 2 -->
  - [x] Add `VerifyShipmentFiscalIntakeCommand` in `Core.Modules.Shipping.Domain.Contracts.Http.Commands` <!-- id: 2.1 -->
  - [x] Add validator in `Core.Modules.Shipping.Application.Validators` <!-- id: 2.2 -->
  - [x] Implement `VerifyShipmentFiscalIntakeHandler` in `ShippingHandlers.cs` <!-- id: 2.3 -->
  - [x] Expose endpoint in `ShipmentsController.cs` <!-- id: 2.4 -->

- [x] 3. Integration Messaging & Audit <!-- id: 3 -->
  - [x] Add `ShipmentFiscalIntakeApprovedDto` & `ShipmentFiscalIntakeApprovedIntegrationEvent` in `Core.Modules.Shared` <!-- id: 3.1 -->
  - [x] Consume event in `Core.Modules.Audit` for immutable audit ledger <!-- id: 3.2 -->

- [x] 4. Testing & Verification <!-- id: 4 -->
  - [x] Add unit tests in `Core.Modules.Shipping.Tests` <!-- id: 4.1 -->
  - [x] Add E2E journey in `Core.Integration.Tests` <!-- id: 4.2 -->
  - [x] Verify `Core.Architecture.Tests` <!-- id: 4.3 -->
  - [x] Run `dotnet test` (228+ green) and `flutter test` (34 green) <!-- id: 4.4 -->
