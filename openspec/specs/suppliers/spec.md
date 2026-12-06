# suppliers Specification

## Purpose
Specification of supplier and vendor relationship management (`Core.Modules.Stock`), covering vendor profile modeling, association with products, and existing administrative gaps.

## Requirements

### Requirement: Supplier Domain Entity (Implemented Model)
The system SHALL maintain a `Supplier` domain entity in `StockContext` containing `Id`, `Name`, `Email`, `Phone`, `Address`, `SalesNumber`, and a many-to-many relationship with `Product`.

#### Scenario: Product entity relates to suppliers
- **WHEN** product queries are executed (`GetProductQueryHandler`, `UpdateProductCommandHandler`)
- **THEN** the entity framework model includes `product.Suppliers`

## Known Gaps and Incomplete Work

### Defect / Gap 1: Missing Supplier CRUD Endpoints
- **Description:** Although the `Supplier` entity, DB mapping, and migration table exist, **no controller (`SuppliersController.cs`) or command handlers exist** to create, view, update, or delete suppliers.
- **Impact:** Suppliers cannot be created or managed by staff through any API endpoint.

### Gap 2: Missing Finance Event Integration
- **Description:** Documentation in `docs/core-api/modules/stock/stock-use-cases.md` specifies "Create Supplier (Finance)", "Update Supplier (Finance)", and "Delete Supplier (Finance)" via reactive integration events, but no Finance module exists to emit these events.
