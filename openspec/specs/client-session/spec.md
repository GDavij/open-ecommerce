# client-session Specification

## Purpose
Specification of customer/client authentication and session lifecycle (`Core.Modules.UserAccess`), including the implemented C# handler, missing HTTP endpoints, and customer onboarding gaps.

## Requirements

### Requirement: Client Session Validation (Implemented Handler)
The system SHALL validate client credentials and issue customer session tokens via `CreateClientSessionCommandHandler`.

#### Scenario: Verify client credentials
- **WHEN** valid client email and password are submitted to `CreateClientSessionCommand`
- **THEN** password derivation is checked against the client salt
- **AND** a customer-scoped JWT token is generated

## Known Gaps and Incomplete Work

### Defect / Gap 1: Missing HTTP Controller Endpoint
- **Description:** `CreateClientSessionCommandHandler` is fully implemented in `Core.Modules.UserAccess/Application/Http/Commands/Clients/CreateClientSession/`, but `ClientsController.cs` was never created in `Core.Modules.UserAccess/API/Controllers/`.
- **Impact:** External web clients or mobile apps have NO HTTP route to authenticate customers.

### Gap 2: Missing Customer Registration (Sign-Up)
- **Description:** No self-service registration endpoint or command exists for new e-commerce clients.
- **Impact:** Customers cannot create accounts; client records can only be created via internal messaging commands (`CreateClientCommand`).

### Gap 3: Missing Social Login / OIDC Federation
- **Description:** No OAuth2/OIDC social login (Google, GitHub, Apple) is supported for customer checkout.
