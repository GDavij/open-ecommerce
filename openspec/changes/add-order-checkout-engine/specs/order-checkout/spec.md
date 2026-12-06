## ADDED Requirements

### Requirement: Shopping Cart Lifecycle
The system SHALL support customer cart management via `/api/v1/ordering/cart`.

#### Scenario: Add item to shopping cart
- **WHEN** an authenticated customer posts a product GUID and quantity to `/api/v1/ordering/cart/items`
- **THEN** the item is added to the cart and subtotal is updated using current product prices

### Requirement: Checkout Orchestration Saga
The system SHALL coordinate checkout via `POST /api/v1/ordering/orders/checkout`.

#### Scenario: Successful order placement
- **WHEN** a customer initiates checkout with cart items and shipping address
- **THEN** the system reserves stock units in the Stock module via `ReserveStockUnitsCommand`
- **AND** processes payment authorization
- **AND** creates an `Order` aggregate with status `Paid`
- **AND** decrements stock units permanently via `DecrementStockUnitsCommand`
- **AND** clears the customer cart
- **AND** publishes `OrderPlacedIntegrationEvent` and `OrderPaidIntegrationEvent`

#### Scenario: Payment failure releases stock
- **WHEN** payment authorization fails during checkout
- **THEN** held stock reservations are released via `ReleaseStockReservationCommand`
- **AND** the cart remains intact
- **AND** an error is returned to the customer without creating a paid order
