# permissions-discovery Specification

## Purpose
Specification of caller permission discovery and sector authorization introspection (`Core.Modules.UserAccess`), enabling clients and frontends to determine access rights.

## Requirements

### Requirement: Caller Permission Discovery Endpoint
The system SHALL expose caller permissions via `GET /api/v1/user-access/auth/permissions`.

#### Scenario: Read permissions from Bearer token
- **WHEN** a request is made with a valid Bearer token in the `Authorization` header
- **THEN** the system decodes the token claims and returns:
  - User identity (`UserId`, `Email`)
  - Global roles (e.g., Administrator)
  - Authorized business sectors (e.g., HumanResources, Stock)

#### Scenario: Anonymous request rejected
- **WHEN** `GET /api/v1/user-access/auth/permissions` is called without a valid Bearer token
- **THEN** the request is rejected with `401 Unauthorized`
