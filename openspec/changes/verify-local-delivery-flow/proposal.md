# Verify the local delivery flow

## Why

A live synthetic delivery check on 2026-11-22 reproduced HTTP 500 from HR collaborator search and an unroutable CreatedCollaboratorIntegrationEvent. Internal legacy handlers were registered with DI but absent from Wolverine discovery. Driver creation returned 200 while the list and IAM handoff were incomplete.

## What changes

- Expose a public HR collaborator-search contract and a public Wolverine adapter delegating to the existing internal implementation.
- Add a public UserAccess adapter for the existing collaborator-created event handler. Preserve existing role, password and idempotency rules.
- Explicitly include both adapters in the host and retain scoped service resolution.
- Add routing regression tests, run the backend suite against isolated databases and verify local MQTT, SignalR and incorrect/correct PIN behavior using clearly labelled synthetic fixtures.

## Boundaries

No phone test (deferred by Gabriel), production deployment, real payment/fiscal calls, remote push, database reset of the existing local stack, or claim of personal-browser verification without Browser MCP connection. Shipping courier-roster provisioning is inspected and reported separately; it is not silently inferred from an HR record.

## Authority

OE-ARCH-001, OE-SEC-001, OE-TEST-001 and OE-GIT-001. Operational owner: Open Ecommerce - Flagship Modular Monolith delivery and mobile tracking roadmap (2026-11-22 verification block).
