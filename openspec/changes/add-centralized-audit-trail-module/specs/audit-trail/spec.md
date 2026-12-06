## ADDED Requirements

### Requirement: Centralized Immutable Audit Ledger
The system SHALL ingest system events and administrative actions into an append-only audit ledger via `Core.Modules.Audit`.

#### Scenario: Ingest audit event from messaging bus
- **WHEN** any security, financial, or state change event occurs across modules
- **THEN** an `AuditLogConsumer` in the Audit module creates an immutable `AuditLogEntry` storing:
  - Timestamp (UTC)
  - Originating module name
  - Action / Event name
  - Actor identity and IP address
  - JSON payload snapshot
- **AND** the record CANNOT be modified or deleted

### Requirement: Compliance Audit Query Endpoint
The system SHALL expose paginated audit query capabilities via `GET /api/v1/audit/logs`.

#### Scenario: Compliance audit search
- **WHEN** an authorized compliance auditor queries `/api/v1/audit/logs?module=Stock&from=2026-11-01`
- **THEN** matching audit logs are returned in chronological order
