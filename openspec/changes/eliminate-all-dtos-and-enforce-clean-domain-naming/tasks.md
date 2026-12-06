# Tasks: Eliminate All DTOs and Enforce Clean Domain Naming

- [x] Rename `Core.Modules.Shared/Messaging/IntegrationEvents/HumanResources/Dtos/` to `Payloads/` or clean records.
- [x] Rename `CollaboratorCreatedDto` and `CollaboratorUpdatedDto` to clean records.
- [x] Rename `Core.Modules.Shared/Messaging/IntegrationEvents/Stock/Dtos/` to `Models/` or `Summaries/`.
- [x] Rename `ProductDto`, `BrandDto`, `MeasureUnitDto`, `ProductTagDto`, `ProductImageDto`, `ProductDetailDto`.
- [x] Rename `DtosMappings/` directories and classes in `Core.Modules.Stock` and `Core.Modules.HumanResources` to `Mappings/`.
- [x] Update call sites across all Handlers, Consumers, Controllers, and Unit Tests.
- [x] Verify solution builds cleanly (`dotnet build OpenEcommerceCore.sln`).
- [x] Verify test suite passes 100% green (`dotnet test OpenEcommerceCore.sln`).
- [x] Regenerate `docs/openapi/openapi.json` and `bruno/openapi.json`.
