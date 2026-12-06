## ADDED Requirements

### Requirement: Client HTTP Session Endpoint
The system SHALL expose `POST /api/v1/user-access/clients/session` to authenticate store clients and return session tokens.

#### Scenario: Successful client login
- **WHEN** a client posts valid registered `Email` and `Password` to `/api/v1/user-access/clients/session`
- **THEN** credentials are authenticated
- **AND** a `200 OK` response with a signed customer JWT token is returned

### Requirement: Self-Service Customer Registration
The system SHALL support customer sign-up via `POST /api/v1/user-access/clients/signup`.

#### Scenario: Successful client registration
- **WHEN** a new user posts name, email, password, and confirmation to `/api/v1/user-access/clients/signup`
- **AND** the email is not already registered
- **THEN** a new `Client` entity is created with hashed credentials
- **AND** `ClientCreatedIntegrationEvent` is published
- **AND** `201 Created` is returned with customer identity
