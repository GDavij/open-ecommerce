# Ordering Module Definition

The **Ordering Module** powers the headless e-commerce checkout engine, shopping carts, order fulfillment lifecycle, and multi-module saga orchestration with stock compensation.

---

## 🎯 Purpose & Scope

The Ordering bounded context orchestrates high-value commerce transactions between buyers, catalog inventory, and fulfillment:
1. **Shopping Cart Management:** Session-persistent and customer-linked carts with real-time price snapshotting.
2. **Checkout Orchestration Saga:** A resilient multi-step saga coordinating inventory holds and payment settlement.
3. **Compensating Transactions (`OE-ARCH-002`):** Automatic rollback of stock reservations in the Stock module if payment authorization fails.
4. **Order Lifecycle Tracking:** Real-time state machine for payment, processing, and fulfillment.

---

## 🏛️ Domain Model

### `ShoppingCart` & `ShoppingCartItem`
- `CustomerId`: Associated customer GUID.
- `Items`: List of cart items with `ProductId`, `Quantity`, and `UnitPrice`.
- `TotalAmount`: Computed sum of all active cart items.

### `Order` & `OrderItem`
Aggregate root:
- `Id`: Order GUID.
- `CustomerId`: Purchasing customer.
- `Status`: `OrderStatus` (`PendingPayment = 1`, `Processing = 2`, `Shipped = 3`, `Delivered = 4`, `Cancelled = 5`).
- `PaymentStatus`: `PaymentStatus` (`Pending = 1`, `Authorized = 2`, `Paid = 3`, `Failed = 4`, `Refunded = 5`).
- `FulfillmentStatus`: `FulfillmentStatus` (`Unfulfilled = 1`, `PartiallyFulfilled = 2`, `Fulfilled = 3`).
- `TotalAmount`: Order total value.
- `Items`: Snapshot of purchased products, unit costs, and quantities.

---

## 🔄 Checkout Orchestration Saga & Compensation

```mermaid
sequenceDiagram
    autonumber
    actor Customer
    participant Ordering as Ordering Module
    participant Stock as Stock Module
    participant Wolverine as Wolverine Outbox
    participant Payment as Payment Gateway

    Customer->>Ordering: POST /api/ordering/v1/Orders/checkout
    Ordering->>Ordering: Create Order (Status: PendingPayment)
    Ordering->>Stock: Invoke ReserveStockUnitsIntegrationCommand
    alt Stock unavailable
        Stock-->>Ordering: Failure
        Ordering-->>Customer: 400 Bad Request (Insufficient Stock)
    else Stock Reserved
        Stock-->>Ordering: Success (ReservationId)
        Ordering->>Payment: Authorize Payment
        alt Payment Authorized
            Ordering->>Stock: Invoke DecrementStockUnitsIntegrationCommand
            Ordering->>Ordering: Status = Processing, PaymentStatus = Paid
            Ordering->>Ordering: Clear Customer Cart
            Ordering->>Wolverine: Publish OrderPaidIntegrationEvent
            Ordering-->>Customer: 200 OK (Order Confirmed)
        else Payment Failed
            Ordering->>Stock: Invoke ReleaseStockReservationIntegrationCommand (Compensation!)
            Ordering->>Ordering: Status = Cancelled, PaymentStatus = Failed
            Ordering->>Wolverine: Publish OrderCancelledIntegrationEvent
            Ordering-->>Customer: 402 Payment Required (Hold Released)
        end
    end
```

---

## 🌐 API Surface

- `GET /api/ordering/v1/Cart`: Retrieve current customer shopping cart.
- `POST /api/ordering/v1/Cart/items`: Add or update item quantity in cart.
- `DELETE /api/ordering/v1/Cart/items/{productId}`: Remove item from cart.
- `POST /api/ordering/v1/Orders/checkout`: Execute checkout saga with automatic inventory reservation and payment processing.
- `GET /api/ordering/v1/Orders`: List customer orders (paginated).
- `GET /api/ordering/v1/Orders/{id}`: Get order details and fulfillment timeline.
- `POST /api/ordering/v1/Orders/{id}/cancel`: Cancel pending order.
