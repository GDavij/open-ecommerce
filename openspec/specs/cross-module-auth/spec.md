# cross-module-auth Specification

## Purpose
Specification of internal authentication contracts and staff synchronization services provided by `UserAccess` to other modules (`Stock`, `HumanResources`).

## Requirements

### Requirement: Sector-Scoped Token Verification
The system SHALL verify whether a collaborator has an active contract for a specific operational sector via `AuthenticateCollaboratorForSectorCommand`.

#### Scenario: Verify sector permission
- **WHEN** an external module sends `AuthenticateCollaboratorForSectorCommand` with a Bearer token and sector enum (e.g. `Stock`)
- **THEN** UserAccess validates token integrity, verifies active status, and checks if the collaborator is assigned to that sector
- **AND** returns an `AuthenticationResult` (`IsAuthenticated = true/false`, collaborator ID, error list)

### Requirement: Client Token Verification
The system SHALL verify client session validity via `AuthenticateClientCommand`.

#### Scenario: Verify client token
- **WHEN** a service sends `AuthenticateClientCommand` with a token
- **THEN** UserAccess returns `AuthenticationResult` indicating token validity

### Requirement: Synchronize Staff Collaborator Mirror
The UserAccess module SHALL maintain an internal mirror of staff collaborators driven by integration commands from HumanResources.

#### Scenario: Mirror collaborator lifecycle commands
- **WHEN** HumanResources dispatches:
  - `CreateCollaboratorCommand`: provisions the shadow collaborator record
  - `UpdateCollaboratorCommand`: updates name and email
  - `DeleteCollaboratorCommand`: sets the deleted flag
  - `AddCollaboratorSectorsCommand`: grants sector privileges
  - `RemoveCollaboratorSectorCommand`: revokes sector privileges
- **THEN** UserAccess applies the update to `UserAccessContext`

## Known Gaps and Incomplete Work
- **Gap 1: In-Process vs Network Bus:** These internal queries currently travel through RabbitMQ via MassTransit `IRequestClient`, adding unnecessary network hops and broker dependencies for what could be synchronous internal in-process queries in a Modular Monolith.
