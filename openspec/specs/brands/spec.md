# brands Specification

## Purpose
Specification of brand catalogue management (`Core.Modules.Stock`), allowing administration of product manufacturers and brands.

## Requirements

### Requirement: Brand CRUD Lifecycle
The system SHALL manage brands via `/api/v1/stock/brands`.

#### Scenario: Create Brand
- **WHEN** `POST /api/v1/stock/brands` is called with `Name` and optional `Description`
- **THEN** a new brand is persisted in the Stock database
- **AND** `BrandCreatedIntegrationEvent` is published

#### Scenario: Retrieve and Search Brands
- **WHEN** `GET /api/v1/stock/brands` is called with pagination (`page`, `pageSize`, optional name filter)
- **THEN** a `PaginatedList<BrandDto>` is returned
- **WHEN** `GET /api/v1/stock/brands/{id}` is called with a brand GUID
- **THEN** the single brand details are returned, or `404 Not Found` if missing

#### Scenario: Update Brand
- **WHEN** `PUT /api/v1/stock/brands` is called with updated name or description
- **THEN** the entity is updated and `BrandUpdatedIntegrationEvent` is published

#### Scenario: Delete Brand
- **WHEN** `DELETE /api/v1/stock/brands/{id}` is called
- **THEN** the brand is deleted and `BrandDeletedIntegrationEvent` is published
