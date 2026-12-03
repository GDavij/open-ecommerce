# product-images Specification

## Purpose
Specification of binary media management for the product catalogue (`Core.Modules.Stock`), managing uploads and deletions backed by Azure Blob Storage / Azurite.

## Requirements

### Requirement: Product Image Upload
The system SHALL support uploading product photos via `POST /api/v1/stock/products/{id}/images`.

#### Scenario: Multipart image upload
- **WHEN** a multipart form containing an image file stream is posted for a valid product
- **THEN** the stream is uploaded to Azure Blob Storage container `product-images`
- **AND** a `ProductImage` entity storing the blob URI is linked to the product in `StockContext`
- **AND** `AddedImageToProductIntegrationEvent` is published

### Requirement: Product Image Deletion
The system SHALL support deleting product photos via `DELETE /api/v1/stock/products/images/{id}`.

#### Scenario: Image removal
- **WHEN** an image deletion request is processed
- **THEN** the blob is removed from Azure Blob Storage
- **AND** the database record is deleted
- **AND** `RemoveImageFromProductIntegrationEvent` is published

## Known Gaps and Incomplete Work
- **Gap 1: Storage Strategy Pattern:** `ProductImage.cs` has `//TODO: Use Strategy Pattern to File Storage` to support local filesystem or AWS S3 interchangeably with Azure Blobs.
