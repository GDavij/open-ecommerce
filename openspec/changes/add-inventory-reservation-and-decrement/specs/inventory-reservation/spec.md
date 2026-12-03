## ADDED Requirements

### Requirement: Atomic Stock Reservation
The system SHALL support reserving product units during checkout via `ReserveStockUnitsCommand`.

#### Scenario: Sufficient available stock
- **WHEN** a reservation request is received for $N$ units of product $P$
- **AND** `(StockUnitCount - ReservedUnitCount) >= N`
- **THEN** `ReservedUnitCount` is incremented by $N$
- **AND** `StockReservedIntegrationEvent` is published
- **AND** reservation ID and expiration timestamp are returned

#### Scenario: Insufficient stock rejected
- **WHEN** requested quantity exceeds available unreserved stock
- **THEN** the reservation is rejected with an out-of-stock error

### Requirement: Stock Reservation Release on Timeout
The system SHALL release expired reservations via `ReleaseStockReservationCommand`.

#### Scenario: Cart abandoned or payment cancelled
- **WHEN** checkout fails, is cancelled, or the reservation TTL expires
- **THEN** `ReservedUnitCount` is decremented by $N$
- **AND** `StockReservationReleasedIntegrationEvent` is published

### Requirement: Stock Decrement on Order Fulfillment
The system SHALL permanently decrement inventory upon payment confirmation via `DecrementStockUnitsCommand`.

#### Scenario: Order completed
- **WHEN** an order is confirmed as paid
- **THEN** `StockUnitCount` and `ReservedUnitCount` are decremented by $N$
- **AND** `StockDecrementedIntegrationEvent` is published
