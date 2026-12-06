# admin-management Specification

## Purpose
Specification of administrator lifecycle management (`Core.Modules.UserAccess`), including initial system bootstrap, paginated search, updates, and safety-gated deletion.

## Requirements

### Requirement: Initial Administrator Bootstrap
The system SHALL permit creating the first administrator without prior authentication when no administrators exist in the database.

#### Scenario: Bootstrap creation
- **WHEN** `POST /api/v1/user-access/administrators` is called with valid name, email, and password
- **AND** the database administrator count is zero
- **THEN** the administrator is created and `201 Created` is returned with the resource path

#### Scenario: Subsequent creation requires admin authorization
- **WHEN** `POST /api/v1/user-access/administrators` is called and at least one administrator already exists
- **THEN** the request SHALL be rejected unless the caller possesses an active administrator Bearer token

### Requirement: Administrator Search and Discovery
The system SHALL return a paginated list of administrators via `GET /api/v1/user-access/administrators`.

#### Scenario: Paginated query
- **WHEN** an administrator calls `GET /api/v1/user-access/administrators?page=1&pageSize=10`
- **THEN** a `PaginatedList<AdministratorDto>` is returned containing `Id`, `Name`, `Email`, and `CreatedAt`

### Requirement: Administrator Profile Updates
The system SHALL allow updating an administrator's name and email via `PUT /api/v1/user-access/administrators/{id}`.

#### Scenario: Successful update
- **WHEN** valid update data is sent for an existing administrator
- **THEN** the record is updated in `UserAccessContext`

### Requirement: Safe Administrator Deletion
The system SHALL prevent deletion of the last remaining administrator in the system.

#### Scenario: Threshold deletion protection
- **WHEN** `DELETE /api/v1/user-access/administrators/{id}` is called
- **THEN** the administrator is deleted ONLY IF at least one other active administrator remains
- **AND** if only one administrator exists, the command is rejected with an error preventing system lockout
