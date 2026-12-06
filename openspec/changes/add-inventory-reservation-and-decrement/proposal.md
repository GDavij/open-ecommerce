## Why
The Stock module currently exposes `StockUnitCount` on products, but has no mechanism to reserve items during checkout or decrement items when orders are paid. Without reservations, concurrent checkouts cause overselling.

## What Changes
- Add `ReservedUnitCount` to the `Product` entity in `Core.Modules.Stock`.
- Implement `ReserveStockUnitsCommand`:
  - Verifies `AvailableStock = (StockUnitCount - ReservedUnitCount) >= RequestedQuantity`.
  - Atomically increments `ReservedUnitCount` with a configurable expiration timeout (e.g., 15 minutes).
  - Publishes `StockReservedIntegrationEvent`.
- Implement `ReleaseStockReservationCommand`:
  - Releases held stock back to available inventory on checkout cancellation or timeout.
  - Publishes `StockReservationReleasedIntegrationEvent`.
- Implement `DecrementStockUnitsCommand`:
  - Decrements both `StockUnitCount` and `ReservedUnitCount` upon confirmed payment.
  - Publishes `StockDecrementedIntegrationEvent`.

## Capabilities
### New Capabilities
- `inventory-reservation`: atomic stock reservation, checkout locking, and decrementing.

### Modified Capabilities
- `inventory-reservation`: closes the missing inventory reservation gap.

## Impact
`Product` entity, EF migration for `ReservedUnitCount`, `StockContext`, Stock command handlers, and shared messaging contracts.
