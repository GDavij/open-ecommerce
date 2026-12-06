## Why
`docs/core-api/modules/stock/stock-use-cases.md` documents restock orders, demand messages, and reactive resolution from Finance, but all use cases were marked `DELAYED` and never implemented. Stock managers have no workflow to order restock units from suppliers.

## What Changes
- Add `RestockOrder` and `RestockOrderItem` entities to `Core.Modules.Stock/Domain/Entities/`.
- Add `RestockOrdersController` at `/api/v1/stock/restock-orders`:
  - `POST`: `CreateRestockOrderCommand` (specifies supplier GUID, products, unit quantities, expected total cost).
  - `GET`: `SearchRestockOrdersQuery` (paginated, filter by status and supplier).
  - `GET /{id}`: `GetRestockOrderQuery`.
  - `DELETE /{id}`: `CancelRestockOrderCommand` (allowed only before financial approval).
  - `POST /{id}/demand-message`: `SendDemandMessageCommand` (transmits replenishment order to supplier contact).
- Add message consumers reacting to Finance events:
  - `RestockOrderApprovedConsumer`: updates status to `ApprovedForFulfillment`.
  - `RestockOrderDeniedConsumer`: updates status to `RejectedByFinance`.
- Implement `ReceiveRestockShipmentCommand`: increments `Product.StockUnitCount` upon physical warehouse delivery.

## Capabilities
### New Capabilities
- `restock-procurement`: procurement restock order lifecycle, supplier dispatch, and physical warehouse receipt.

### Modified Capabilities
- `restock-procurement`: unblocks the delayed restock procurement workflow.

## Impact
`Core.Modules.Stock/Domain/Entities/RestockOrder.cs`, `StockContext` migration, Stock commands, controllers, and consumers.
