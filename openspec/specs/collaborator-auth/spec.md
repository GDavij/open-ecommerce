# collaborator-auth Specification

## Purpose
Specification of staff collaborator authentication and session token generation (`Core.Modules.UserAccess`), validating staff credentials and issuing sector-scoped JWT tokens.

## Requirements

### Requirement: Collaborator Session Token Generation
The system SHALL authenticate collaborators and generate signed JWT tokens via `POST /api/v1/user-access/collaborators/session`.

#### Scenario: Successful collaborator authentication
- **WHEN** a collaborator submits registered `Email` and `Password`
- **THEN** password derivation is validated against `USER_ACCESS_DERIVATION_SECURITY_KEY`
- **AND** if active and not marked deleted, a JWT token signed with `USER_ACCESS_JWT_SECURITY_KEY` is returned
- **AND** the token contains `sub` (collaborator GUID), `email`, roles, and assigned sector permissions

#### Scenario: Rejected collaborator authentication
- **WHEN** credentials match a collaborator marked deleted or the password hash is invalid
- **THEN** the request is rejected with `401 Unauthorized`

## Known Gaps and Incomplete Work
- **Gap 1: Missing Token Refresh:** No refresh token endpoint exists; staff must re-authenticate on token expiry.
- **Gap 2: Missing MFA / 2FA:** No two-factor authentication for staff access.
- **Gap 3: Missing Password Recovery:** No self-service password reset mechanism exists.
