# contracts Specification

## Purpose
Specification of labor contracts management (`Core.Modules.HumanResources`), governing employment terms, multi-sector assignments, duplicate sector constraints, and collaborator deletion cascading.

## Requirements

### Requirement: Employment Contracts Lifecycle
The system SHALL manage employment contracts via `/api/v1/human-resources/contracts`.

#### Scenario: Add contracts to existing collaborator
- **WHEN** `POST /api/v1/human-resources/contracts` is called
- **THEN** new contracts are attached to the collaborator
- **AND** `AddedContractsIntegrationEvent` is published

### Requirement: Single Active Contract per Sector Rule
The system SHALL prohibit a collaborator from holding multiple simultaneous active contracts for the same operational sector.

#### Scenario: Rejection of duplicate active sector contract
- **WHEN** a contract is added for a sector where the collaborator already has an unbroken, active contract
- **THEN** the operation is rejected with a validation failure

### Requirement: Breaking Contract Cascades to Collaborator Deletion
The system SHALL support breaking contracts via `PATCH /api/v1/human-resources/contracts/break/{id}`.

#### Scenario: Break contract
- **WHEN** a contract is broken
- **THEN** its status is marked as broken
- **AND** `BrokeContractIntegrationEvent` is published
- **AND** IF this was the collaborator's only remaining active contract, the collaborator entity is automatically deleted as well

### Requirement: Search and Retrieve Contracts
The system SHALL support paginated searches via `GET /api/v1/human-resources/contracts` and retrieval by GUID via `GET /api/v1/human-resources/contracts/{id}`.
