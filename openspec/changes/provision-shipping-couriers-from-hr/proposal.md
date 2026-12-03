# Provision Shipping couriers from HR Drivers

## Why

HR Driver creation now persists the staff/account record but Shipping's distinct courier roster remains empty. Operators cannot discover that identity through the roster API for shipment assignment.

## Design

- HR emits a dedicated DriverRegisteredIntegrationEvent containing only collaborator identity, display name and phone. Other staff roles produce no driver event; the existing account-provisioning event remains separate.
- HR staff persistence and both outgoing messages use Wolverine's EF Core transactional outbox. Its ancillary PostgreSQL message store is enrolled against the HR context so recovery uses the same database as the staff transaction (OE-DATA-001).
- Shipping consumes only the shared contract. A courier uses the HR identity as its stable key. Repeated registration is a no-op, including for deactivated couriers. No concrete module references or cross-module database reads (OE-ARCH-001).
- Existing roster and shipment dispatch APIs are reused. Verify driver selection by reading the roster and dispatching with its returned identity. This change does not introduce a new assignment UI or migrate old staff records.

## Acceptance

Driver-only event eligibility, contact mapping, stable courier identity, duplicate delivery/deactivation safety, real roster selection and shipment assignment, and local synthetic tracking/PIN delivery are covered. All 11 backend suites must pass. No remote push, production deployment, or phone test; personal-browser visual checks depend on the user-requested Browser MCP connection.

## Owner

Open Ecommerce - Flagship Modular Monolith delivery and mobile tracking roadmap, 2026-11-22 roster bridge block. Decisions OE-ARCH-001, OE-DATA-001, OE-TEST-001 and OE-GIT-001 govern.
