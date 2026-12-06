## 1. Entity & Migrations
- [x] 1.1 Model `RestockOrder` and `RestockOrderItem` entities in Stock
- [x] 1.2 Generate EF Core migration in `StockContext`

## 2. Commands & Controllers
- [x] 2.1 Implement `CreateRestockOrderCommand`, `CancelRestockOrderCommand`, and `SendDemandMessageCommand`
- [x] 2.2 Implement `ReceiveRestockShipmentCommand` with inventory increment logic
- [x] 2.3 Expose `RestockOrdersController`
- [x] 2.4 Add `RestockOrderApprovedConsumer` and `RestockOrderDeniedConsumer`

## 3. Tests
- [x] 3.1 Unit tests for restock order lifecycle and inventory increment verification
