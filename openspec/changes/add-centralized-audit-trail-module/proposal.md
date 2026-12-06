## Why
Early documentation in `docs/core-api/modules/audit/audit-definition.md` planned an Audit module for anomaly detection and access tracking, but it was left as `TODO: DEFINITION` with 0% code. The system currently has no immutable compliance audit trail.

## What Changes
- Create `Core.Modules.Audit` as an autonomous bounded context with its own database (`audit-postgres-db`).
- Entity: `AuditLogEntry` (Id, Timestamp, ModuleName, Action, ActorId, ActorType [Collaborator, Client, System], IpAddress, DetailsJson, CorrelationId).
- Event Consumers: Listens to all critical system events across modules:
  - UserAccess: `CollaboratorLoginNotification`, `ClientLoginNotification`, Administrator changes.
  - Stock: `ProductCreated`, `ProductDeleted`, `PriceChanged`.
  - HumanResources: `CollaboratorCreated`, `ContractsBroke`.
  - Finance: `RestockOrderApproved`, `VendorInvoicePaid`.
- API Endpoint at `/api/v1/audit/logs`:
  - `GET`: query and filter immutable audit records (by module, date range, actor, action) for compliance and security auditing.

## Capabilities
### New Capabilities
- `audit-trail`: centralized immutable audit logging and compliance reporting.

### Modified Capabilities
- `audit-trail`: closes the missing Audit module gap.

## Impact
New project `Core.Modules.Audit`, `AuditContext`, new PostgreSQL database, migrations, and event consumers.
