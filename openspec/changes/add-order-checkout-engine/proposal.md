## Why
Open Ecommerce currently lacks the customer-facing e-commerce transactional loop: cart management, checkout orchestration, payment charging, order placement, and fulfillment tracking. The system cannot perform sales.

## What Changes
- Create `Core.Modules.Ordering` as an autonomous bounded context with its own database (`ordering-postgres-db`).
- Entities:
  - `ShoppingCart`: CustomerId, items, quantities, calculated subtotal and discounts.
  - `Order`: CustomerId, order items snapshot (with frozen unit prices), shipping address, payment status (`Pending`, `Paid`, `Failed`), fulfillment status (`Processing`, `Shipped`, `Delivered`, `Cancelled`).
- API Endpoints at `/api/v1/ordering`:
  - Cart: `GET /cart`, `POST /cart/items`, `PUT /cart/items/{id}`, `DELETE /cart/items/{id}`.
  - Checkout: `POST /orders/checkout` (initiates checkout, reserves stock via `ReserveStockUnitsCommand`, triggers payment gateway simulation, places order).
  - Orders: `GET /orders` (customer order history), `GET /orders/{id}`, `POST /orders/{id}/cancel`.
- Events: Publishes `OrderPlacedIntegrationEvent`, `OrderPaidIntegrationEvent`, and `OrderCancelledIntegrationEvent`.

## Capabilities
### New Capabilities
- `order-checkout`: end-to-end shopping cart, checkout orchestration saga, order placement, and lifecycle management.

### Modified Capabilities
- `order-checkout`: closes the missing e-commerce checkout engine gap.

## Impact
New project `Core.Modules.Ordering`, `OrderingContext`, new PostgreSQL database, migrations, coordination with `Stock` (inventory reservation).
