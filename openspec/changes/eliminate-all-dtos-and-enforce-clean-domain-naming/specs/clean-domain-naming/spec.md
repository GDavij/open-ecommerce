# Spec: Clean Domain Naming (No DTOs)

## Specification Rules

### R-NAME-01: Zero DTO Tolerance
- No class, record, struct, interface, property, parameter, variable, or namespace in the solution may contain the substring `Dto` or `DTO` (case-insensitive).

### R-NAME-02: Message Payloads
- Integration event payloads must represent domain events or domain state snapshots:
  - `CreatedCollaboratorIntegrationEvent` holds `CollaboratorCreatedPayload` or direct properties.
  - `ProductUpdatedIntegrationEvent` holds `ProductSummary`.

### R-NAME-03: Mapping Namespace and Classes
- Mapping classes must reside in namespace `*.Domain.Mappings` and end with `*Mappings` (e.g. `ProductMappings`, `BrandMappings`, `CollaboratorMappings`).
- The mapper methods must be named `MapToProductSummary()`, `MapToBrandItem()`, `MapToCollaboratorRegistration()`.
