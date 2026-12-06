## 1. Implementation
- [x] 1.1 Add `ReservedUnitCount` to `Product.cs` and generate EF Core migration in Stock
- [x] 1.2 Implement `ReserveStockUnitsCommand`, validator, and handler
- [x] 1.3 Implement `ReleaseStockReservationCommand` and handler
- [x] 1.4 Implement `DecrementStockUnitsCommand` and handler
- [x] 1.5 Add integration event records to `Core.Modules.Shared/Messaging/IntegrationEvents/Stock/`

## 2. Tests & Verification
- [x] 2.1 Concurrency unit test verifying that two simultaneous requests cannot over-reserve stock
- [x] 2.2 Verify decrement and release state transitions
