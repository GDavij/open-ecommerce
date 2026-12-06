## Why
The `Supplier` entity exists in `Core.Modules.Stock/Domain/Entities/Supplier.cs` with an active EF Core mapping and table, and is linked to `Product`. However, no API controllers, commands, or queries exist to manage suppliers. Staff cannot create, update, list, or delete vendors.

## What Changes
- Add `SuppliersController` at `/api/v1/stock/suppliers` with full CRUD:
  - `POST`: `CreateSupplierCommand` (name, email, phone, address).
  - `GET`: `SearchSuppliersQuery` (paginated, search by name).
  - `GET /{id}`: `GetSupplierQuery`.
  - `PUT`: `UpdateSupplierCommand`.
  - `DELETE /{id}`: `DeleteSupplierCommand`.
- Publish `SupplierCreatedIntegrationEvent`, `SupplierUpdatedIntegrationEvent`, and `SupplierDeletedIntegrationEvent`.
- Support attaching suppliers to products during product creation and update.

## Capabilities
### New Capabilities
- `suppliers`: full supplier lifecycle management in Stock.

### Modified Capabilities
- `suppliers`: closes the missing CRUD endpoints defect.

## Impact
`Core.Modules.Stock/API/Controllers/SuppliersController.cs`, application commands/queries in Stock, integration events in Shared.
