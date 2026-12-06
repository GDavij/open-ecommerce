# products Specification

## Purpose
Specification of core product entity lifecycle, validation rules, stock unit counts, and multi-tier specification details (`Core.Modules.Stock`).

## Requirements

### Requirement: Comprehensive Product Creation
The system SHALL support creating products with nested physical measurements, technical details, and general attributes via `POST /api/v1/stock/products`.

#### Scenario: Successful product creation
- **WHEN** `POST /api/v1/stock/products` is called with:
  - `BrandId` (valid foreign key to Brand)
  - `Name`, `Description`, `Price`, `StockUnitCount`
  - `Sku`, `Ean`, `Upc` (unique codes)
  - `TagsIds` (list of valid tag GUIDs)
  - `Measurements`: list of `{ name, value, showOrder, measureUnitId }`
  - `TechnicalDetails`: list of `{ name, value, showOrder, measureUnitId }`
  - `OtherDetails`: list of `{ name, value, showOrder, measureUnitId }`
- **THEN** the product and its child collections are persisted atomically
- **AND** `ProductCreatedIntegrationEvent` is published

### Requirement: Product Integrity and Business Constraints
The system SHALL enforce strict uniqueness and relational validation on all product commands.

#### Scenario: Rejection of duplicate identification codes
- **WHEN** a product is submitted with an EAN, UPC, or SKU already present in the database
- **THEN** the command is rejected with a validation failure and no data is written

#### Scenario: Rejection of invalid foreign keys
- **WHEN** a product references a non-existent `BrandId`, `TagId`, or `MeasureUnitId`
- **THEN** the command is rejected with an entity-not-found validation error

#### Scenario: Rejection of duplicate detail ordering
- **WHEN** detail items within `Measurements`, `TechnicalDetails`, or `OtherDetails` share the same `showOrder` value
- **THEN** the command is rejected with an ordering collision error

### Requirement: Product Search and Retrieval
The system SHALL support querying products via `/api/v1/stock/products`.

#### Scenario: Filtered paginated search
- **WHEN** `GET /api/v1/stock/products` is called with name, brand, or price bounds
- **THEN** matching products are returned in a `PaginatedList<ProductDto>` including brand details, tag lists, and specifications

### Requirement: Product Modification and Deletion
The system SHALL support updating and deleting products via `PUT /api/v1/stock/products` and `DELETE /api/v1/stock/products/{id}`.

#### Scenario: Update product
- **WHEN** valid update data is submitted
- **THEN** product fields and specification collections are updated, and `ProductUpdatedIntegrationEvent` is published

#### Scenario: Delete product
- **WHEN** a product is deleted
- **THEN** the product and all associated detail records are removed, and `ProductDeletedIntegrationEvent` is published

## Known Gaps and Incomplete Work
- **Gap 1: Detail Polymorphism:** `Product.cs` contains `// TODO: Apply Polymorphism in List<MeasurementDetail>, List<TechnicalDetail>, List<OtherDetail>`.
