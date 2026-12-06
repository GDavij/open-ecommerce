## 1. Project Setup
- [x] 1.1 Create `Core.Modules.Ordering` project and EF Core `OrderingContext`
- [x] 1.2 Model `ShoppingCart`, `CartItem`, `Order`, `OrderItem`, and status enums
- [x] 1.3 Generate initial EF Core migration for Ordering

## 2. Business Logic & Saga
- [x] 2.1 Implement Cart commands (Add, Update Quantity, Remove, Clear)
- [x] 2.2 Implement `CheckoutOrderCommand` with compensation saga (reserve stock, charge, confirm/rollback)
- [x] 2.3 Expose `CartController` and `OrdersController`
- [x] 2.4 Wire `OrderPlacedIntegrationEvent` and `OrderPaidIntegrationEvent`

## 3. Tests
- [x] 3.1 Unit tests for checkout compensation on payment failure (stock is released)
- [x] 3.2 Unit test for checkout success (stock is decremented, cart is cleared)
