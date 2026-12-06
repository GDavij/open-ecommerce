# Proposal: Eliminate All DTOs and Enforce Clean Domain Naming

## Problem Statement
The codebase contains legacy classes and namespaces suffixed with `Dto` or `Dtos` (e.g., `CollaboratorCreatedDto`, `ProductDto`, `BrandDto`, `DtosMappings`). This introduces anemic naming conventions that obscure domain meaning, violate ubiquitous language, and generate clutter.

## Proposed Changes
1. **Ban the `Dto` suffix/infix permanently across the solution (`OE-DOMAIN-001`).**
2. Rename all integration event payloads from `*Dto` to clean domain records:
   - `CollaboratorCreatedDto` -> `CollaboratorCreatedPayload` (or direct event payload)
   - `CollaboratorUpdatedDto` -> `CollaboratorUpdatedPayload`
   - `ProductDto` -> `ProductSummary`
   - `ProductDetailDto` -> `ProductDetail`
   - `BrandDto` -> `BrandItem`
   - `MeasureUnitDto` -> `MeasureUnitItem`
   - `ProductTagDto` -> `ProductTagItem`
   - `ProductImageDto` -> `ProductImageItem`
3. Rename all `DtosMappings` directories and classes to `Mappings`:
   - `CollaboratorToDtoMappings.cs` -> `CollaboratorMappings.cs`
   - `ProductToDtoMappings.cs` -> `ProductMappings.cs`
   - `BrandToDtoMappings.cs` -> `BrandMappings.cs`
   - `MeasureUnitToDtoMappings.cs` -> `MeasureUnitMappings.cs`
4. Update all references in command handlers, query handlers, controllers, and tests.
5. Add architecture test rule in `Core.Integration.Tests` / `Core.Architecture.Tests` asserting that no type in the entire solution contains `Dto` in its name.

## Impact & Verification
- Ensures 100% clean domain modeling and ubiquitous language.
- Re-run full test suite (`dotnet test OpenEcommerceCore.sln`) to guarantee 100% green tests after refactoring.
