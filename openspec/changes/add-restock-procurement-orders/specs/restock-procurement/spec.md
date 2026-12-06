## ADDED Requirements

### Requirement: Restock Order Creation and Management
The system SHALL support creating and tracking restock orders via `/api/v1/stock/restock-orders`.

#### Scenario: Create Restock Order
- **WHEN** `POST /api/v1/stock/restock-orders` is called with valid `SupplierId` and item list `[ProductId, Quantity, CostPerUnit]`
- **THEN** a `RestockOrder` is persisted with initial status `PendingFinancialApproval`
- **AND** `RestockOrderCreatedIntegrationEvent` is published for Finance budget clearance

#### Scenario: Send Demand Message to Supplier
- **WHEN** an approved restock order is dispatched via `POST /api/v1/stock/restock-orders/{id}/demand-message`
- **THEN** the order status transitions to `DemandSentToSupplier`
- **AND** a formal procurement demand record is generated

### Requirement: Receive Shipment and Increment Inventory
The system SHALL increment available inventory upon warehouse delivery via `POST /api/v1/stock/restock-orders/{id}/receive`.

#### Scenario: Physical delivery received
- **WHEN** warehouse staff confirm receipt of items
- **THEN** `Product.StockUnitCount` is incremented for each delivered item
- **AND** the restock order status updates to `Fulfilled`
- **AND** `RestockShipmentReceivedIntegrationEvent` is published
