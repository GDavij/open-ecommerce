# Tasks

- [x] Add a minimal shared driver registration event and HR transactional publication.
- [x] Provision Shipping couriers idempotently using stable HR identities.
- [x] Cover driver-only eligibility, contact/identity mapping, duplicate delivery and retained deactivation.
- [x] Pass all backend suites and relevant frontend checks.
- [x] Verify synthetic create -> roster selection -> dispatch assignment -> MQTT/SignalR -> PIN delivery.
- [x] Record observed scope, remaining boundaries and evidence in the existing TaskNote.

## Verification — 2026-11-22

- Backend: 351 passed, 0 failed across all 11 projects. Integration: 66 passed. The new tests cover driver-only producer eligibility, enrolled-outbox use and save failure propagation, stable identity/contact mapping, idempotent replay retaining deactivation, and the real API create -> roster -> shipment-assignment journey.
- Live local host: 21 checks passed. A synthetic Driver automatically reached Shipping's roster with the same HR identity, name and phone. The roster-returned identity was selected for shipment dispatch. MQTT coordinates were acknowledged, persisted and broadcast over authenticated SignalR; an invalid PIN was rejected and the correct PIN completed delivery. UserAccess's Driver role and native message-storage tables in HR's database were independently verified in PostgreSQL.
- See adjacent `verification.json` for the sanitised receipt and hashes. Runtime evidence remains in `/tmp/open-ecommerce-roster-20261122/`; backend logs are in `/tmp/open-ecommerce-delivery-20261122/backend-tests-roster.log`. Neither credential values nor the delivery PIN are included here.
- Tests reused the separate verification databases from the previous milestone. Existing application databases were not reset.
- Frontend sources and API request/response contracts are unchanged; the preceding 84/84 Flutter receipt remains applicable. Browser MCP was checked again and exposed only app surfaces, so no personal-browser visual acceptance is claimed.

## Boundaries

This handles new Driver registration. Existing HR records are not backfilled, later profile/removal events are not synchronised, and this package adds no assignment UI. Selection/assignment is verified through the existing APIs. Phone and driver-scoped mobile acceptance remain deferred. No production deployment or remote push.
