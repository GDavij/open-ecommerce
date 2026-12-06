# module-messaging Specification

## Purpose
Specification of all internal (MediatR in-process) and cross-module (MassTransit/RabbitMQ distributed) communication mechanisms, cataloguing every command, query, and integration event across the Open Ecommerce system.

---

## Implemented Requirements (As-Is Codebase)

### Requirement: In-Process Command and Query Dispatch (MediatR)
Every HTTP endpoint SHALL dispatch an in-process command or query through MediatR (`ISender` / `IMediator`).

#### Scenario: Validation pipeline
- **WHEN** a command or query is dispatched
- **THEN** FluentValidation validators registered in the DI container validate the payload before handler execution

---

### Requirement: Full Integration Events Catalogue
The system SHALL publish the following integration events to RabbitMQ upon state changes in domain modules:

#### Stock Module Events
- `BrandCreatedIntegrationEvent`: published when a brand is added
- `BrandUpdatedIntegrationEvent`: published when a brand is updated
- `BrandDeletedIntegrationEvent`: published when a brand is deleted
- `MeasureUnitCreatedIntegrationEvent`: published when a unit of measure is added
- `MeasureUnitUpdatedIntegrationEvent`: published when a unit of measure is updated
- `MeasureUnitDeletedIntegrationEvent`: published when a unit of measure is deleted
- `ProductCreatedIntegrationEvent`: published with full product DTO and details on product creation
- `ProductUpdatedIntegrationEvent`: published when product attributes or details are modified
- `ProductDeletedIntegrationEvent`: published when a product is deleted
- `AddedImageToProductIntegrationEvent`: published when an image is uploaded and attached
- `RemoveImageFromProductIntegrationEvent`: published when an image is deleted
- `ProductTagCreatedIntegrationEvent`: published when a tag is created
- `ProductTagUpdatedIntegrationEvent`: published when a tag is updated
- `ProductTagDeletedIntegrationEvent`: published when a tag is deleted

#### Human Resources Module Events
- `CreatedCollaboratorIntegrationEvent`: published when a collaborator is created with initial contract
- `UpdatedCollaboratorIntegrationEvent`: published when collaborator data is modified
- `DeletedCollaboratorIntegrationEvent`: published when a collaborator is deleted
- `AddedContractsIntegrationEvent`: published when new contracts are assigned
- `BrokeContractIntegrationEvent`: published when an active contract is broken

---

### Requirement: Full Cross-Module Commands and Queries Catalogue
Modules SHALL communicate across boundaries using typed messaging contracts in `Core.Modules.Shared/Messaging/`:

#### Cross-Module Commands
- `AuthenticateClientCommand`: verifies client Bearer token and returns `AuthenticationResult`
- `AuthenticateCollaboratorForSectorCommand`: verifies collaborator token and sector permission
- `CreateCollaboratorCommand`: provisions shadow collaborator in UserAccess
- `UpdateCollaboratorCommand`: synchronizes collaborator name/email in UserAccess
- `DeleteCollaboratorCommand`: marks shadow collaborator deleted in UserAccess
- `AddCollaboratorSectorsCommand`: adds sector permission to shadow collaborator
- `RemoveCollaboratorSectorCommand`: revokes sector permission from shadow collaborator

#### Cross-Module Request/Response Queries
- `GetAdministratorsIdsQuery`: returns list of administrator GUIDs
- `GetCollaboratorIsAdminQuery`: returns boolean indicating administrator status
- `GetCollaboratorIsDeletedQuery`: returns boolean indicating deletion status
- `GetCollaboratorsIdsFromSectorQuery`: returns collaborator GUIDs belonging to a sector
- `GetDeletedCollaboratorsIdsCommandQuery`: returns GUIDs of all soft-deleted collaborators

---

## Unfinished and Incomplete Features (Gap Catalogue)

### Requirement: Missing Transactional Outbox (Dual-Write Vulnerability)
Handlers save state to PostgreSQL via `DbContext.SaveChangesAsync()` and immediately call `_publishEndpoint.Publish()`. If the message broker or network fails after the database commit, the integration event is permanently lost, causing cross-module state divergence.
- **STATUS:** **UNFINISHED — Transactional Outbox pattern is not implemented.**

### Requirement: Domain Entity Infrastructure Coupling
In `Core.Modules.HumanResources/Domain/Entities/Collaborator.cs`:
- Line 24: `public async Task<bool> IsAdmin(IRequestClient<GetCollaboratorIsAdminQuery> requestClient)`
- Line 30: `public async Task<bool> IsDeleted(IRequestClient<GetCollaboratorIsDeletedQuery> requestClient)`
Domain entities directly depend on MassTransit `IRequestClient`, violating Domain-Driven Design (DDD) isolation rules.
- **STATUS:** **UNFINISHED — Leaky abstraction requiring application port decoupling.**

### Requirement: Missing Circuit Breaker and Retry Policies
Handlers across Stock and HumanResources lack Polly retry policies, causing transient network errors during message publishing to fail the entire user request.
- **STATUS:** **UNFINISHED — Flagged with `//TODO: Add Retry with Polly` in 15 handlers.**
