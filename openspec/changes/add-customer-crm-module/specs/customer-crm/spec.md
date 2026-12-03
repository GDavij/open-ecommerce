## ADDED Requirements

### Requirement: Customer Profile Management
The system SHALL support customer self-service profile and address management via `/api/v1/customers/me`.

#### Scenario: Customer queries self-profile
- **WHEN** an authenticated customer calls `GET /api/v1/customers/me`
- **THEN** customer demographic details, primary addresses, and membership segment are returned

#### Scenario: Manage address book
- **WHEN** an authenticated customer adds a shipping or billing address via `POST /api/v1/customers/me/addresses`
- **THEN** the address is validated and stored in `CustomersContext`

### Requirement: Staff Customer 360-Degree CRM View
The system SHALL provide staff collaborators with search, segmentation, and interaction logging capabilities via `/api/v1/customers`.

#### Scenario: Staff searches customer accounts
- **WHEN** an authorized staff member calls `GET /api/v1/customers?segment=VIP&name=Silva`
- **THEN** matching customers are returned with summary metrics (total spend, order count, account status)

#### Scenario: Staff logs customer interaction
- **WHEN** a staff collaborator calls `POST /api/v1/customers/{id}/interactions` with interaction type (call, ticket, inquiry) and notes
- **THEN** an immutable `CustomerInteraction` entry is appended to the customer history timeline with the collaborator ID and timestamp
