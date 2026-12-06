# product-tags Specification

## Purpose
Specification of product categorisation tags (`Core.Modules.Stock`), managing metadata labels applied to items in the store.

## Requirements

### Requirement: Product Tag Lifecycle
The system SHALL manage product tags via `/api/v1/stock/tags`.

#### Scenario: Tag CRUD operations
- **WHEN** requests are made to `/api/v1/stock/tags`:
  - `POST`: creates a tag with `Name` and `Description`; publishes `ProductTagCreatedIntegrationEvent`
  - `GET`: searches tags with pagination
  - `GET /{id}`: retrieves a single tag by GUID
  - `PUT`: updates tag attributes; publishes `ProductTagUpdatedIntegrationEvent`
  - `DELETE /{id}`: deletes the tag; publishes `ProductTagDeletedIntegrationEvent`
