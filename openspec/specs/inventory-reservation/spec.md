# inventory-reservation Specification

## Purpose
Specification of real-time inventory reservation, stock locking during checkout, and inventory decrementing (`Core.Modules.Stock`).

## Requirements

### Requirement: Inventory Reservation During Checkout (Gap)
The system SHALL support reserving stock units when a customer begins checkout to prevent overselling.

## Known Gaps and Incomplete Work

### Gap 1: Missing Stock Reservation Endpoints
- **Description:** No command or messaging consumer exists to hold stock for an in-flight cart or reservation timer.
- **Impact:** If multiple customers purchase the last unit simultaneously, there is no concurrency guard to prevent inventory overselling.

### Gap 2: Missing Stock Decrement on Order Payment
- **Description:** No handler exists to decrement `Product.StockUnitCount` upon successful order completion.
