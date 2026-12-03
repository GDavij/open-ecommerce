# Audit Module Definition

The **Audit Module** provides centralized, immutable compliance audit logging across all bounded contexts in the Open Ecommerce platform.

---

## 🎯 Purpose & Scope

In an enterprise commerce, ERP, and CRM platform, auditing must be decoupled from business transaction logic to ensure tamper-proof event capture, compliance reporting (SOX, GDPR, LGPD), and security forensics.

The Audit Module:
1. Subscribes asynchronously to all domain and integration events across modules via WolverineFx.
2. Persists immutable records into an independent PostgreSQL ledger database (`audit-postgres-db`).
3. Exposes a protected search and query API for compliance officers and security auditors.

---

## 🏛️ Domain Model

### `AuditLogEntry`
An immutable ledger record capturing an event occurrence:
- `Id`: Unique event tracking GUID.
- `TimestampUtc`: Accurate UTC timestamp of record ingestion.
- `ModuleName`: Source bounded context (`Stock`, `UserAccess`, `Ordering`, `Finance`, `HumanResources`, `Customers`).
- `Action`: Operation or event name (`StockReserved`, `StockDecremented`, `OrderPlaced`, `OrderPaid`, `RestockOrderApproved`, `ClientCreated`, etc.).
- `ActorId`: GUID of the collaborator, customer, or system initiating the change (nullable for background jobs).
- `ActorType`: Originator category (`Collaborator`, `Client`, `System`).
- `IpAddress`: Network IP address (optional).
- `DetailsJson`: Serialized JSON payload containing event state at the time of execution.
- `CorrelationId`: Trace/correlation GUID linking multi-step sagas.

---

## 📡 Cross-Module Event Subscribers

The module consumes integration events without coupling to concrete module projects:
- **`StockReservedIntegrationEvent`**: Audits inventory hold creation.
- **`StockDecrementedIntegrationEvent`**: Audits inventory stock deductions.
- **`StockReservationReleasedIntegrationEvent`**: Audits hold cancellations or checkout failure compensations.
- **`OrderPlacedIntegrationEvent`**: Audits initial shopping cart order placements.
- **`OrderPaidIntegrationEvent`**: Audits successful payments and checkout completions.
- **`OrderCancelledIntegrationEvent`**: Audits order cancellations and customer terminations.
- **`RestockOrderApprovedIntegrationEvent`**: Audits financial procurement clearances.
- **`RestockOrderDeniedIntegrationEvent`**: Audits procurement restock rejections.
- **`ClientCreatedIntegrationEvent`**: Audits new self-service customer registrations.
- **`SupplierCreatedIntegrationEvent`**: Audits new vendor catalog onboardings.

---

## 🌐 API Surface

- `GET /api/audit/v1/AuditLogs`: Paginated audit log search with filters for `moduleName`, `action`, `actorId`, and date ranges (`fromUtc`, `toUtc`). Requires `audit:read` policy or `Auditor` / `Administrator` role.
