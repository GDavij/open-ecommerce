# collaborators Specification

## Purpose
Specification of staff collaborator management (`Core.Modules.HumanResources`), enforcing business rules around mandatory initial contracts, email uniqueness, sector assignments, and cascading termination.

## Requirements

### Requirement: Mandatory Initial Contract on Creation
The system SHALL require at least one valid employment contract when creating a new collaborator via `POST /api/v1/human-resources/collaborators`.

#### Scenario: Collaborator creation with contract
- **WHEN** `POST /api/v1/human-resources/collaborators` is called with personal info, address, and at least one contract
- **AND** the email is unique across all active collaborators
- **THEN** the collaborator and initial contract are created atomically
- **AND** `CreatedCollaboratorIntegrationEvent` is published to notify UserAccess and Stock

#### Scenario: Collaborator creation without contract rejected
- **WHEN** creation is attempted without an initial contract
- **THEN** the command is rejected with a validation failure

### Requirement: Collaborator Profile Updates
The system SHALL permit updating personal info and address via `PUT /api/v1/human-resources/collaborators`.

#### Scenario: Update collaborator
- **WHEN** valid update data is submitted
- **THEN** the collaborator record is updated and `UpdatedCollaboratorIntegrationEvent` is published

### Requirement: Cascading Termination on Collaborator Deletion
The system SHALL automatically terminate/break all active contracts when a collaborator is deleted via `DELETE /api/v1/human-resources/collaborators/{id}`.

#### Scenario: Delete collaborator breaks active contracts
- **WHEN** a collaborator is deleted
- **THEN** all associated active contracts are marked broken
- **AND** the collaborator record is deleted
- **AND** `DeletedCollaboratorIntegrationEvent` is published

### Requirement: Collaborator Search and Queries
The system SHALL support searching collaborators by name, email, or sector via `GET /api/v1/human-resources/collaborators` and retrieval by GUID via `GET /api/v1/human-resources/collaborators/{id}`.

## Known Gaps and Incomplete Work
- **Gap 1: Query Optimization:** `SearchCollaboratorsQueryHandler.cs` has `//TODO: optimize Query complex costly searches` for large-scale employee directories.
