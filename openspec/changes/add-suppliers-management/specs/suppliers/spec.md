## ADDED Requirements

### Requirement: Supplier Management Endpoints
The system SHALL expose complete CRUD endpoints for suppliers via `/api/v1/stock/suppliers`.

#### Scenario: Create Supplier
- **WHEN** `POST /api/v1/stock/suppliers` is called with supplier name, valid email, phone, and address
- **THEN** a new `Supplier` entity is persisted in `StockContext`
- **AND** `SupplierCreatedIntegrationEvent` is published
- **AND** `201 Created` is returned with the resource path

#### Scenario: Search and Query Suppliers
- **WHEN** `GET /api/v1/stock/suppliers` is called with pagination parameters
- **THEN** matching suppliers are returned in a `PaginatedList<SupplierDto>`
- **WHEN** `GET /api/v1/stock/suppliers/{id}` is called with a supplier GUID
- **THEN** single supplier details including active supplied products are returned

#### Scenario: Update Supplier
- **WHEN** `PUT /api/v1/stock/suppliers` is called with modified contact details
- **THEN** the record is updated and `SupplierUpdatedIntegrationEvent` is published

#### Scenario: Delete Supplier
- **WHEN** `DELETE /api/v1/stock/suppliers/{id}` is called
- **THEN** the supplier is deleted if not locked by active procurement contracts
- **AND** `SupplierDeletedIntegrationEvent` is published
