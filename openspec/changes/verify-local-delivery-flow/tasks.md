# Tasks

- [x] Reproduce missing HR search and UserAccess event routing on the live local host.
- [x] Register public Wolverine adapters without exposing module persistence.
- [x] Add and pass regression tests and the backend suite using isolated databases.
- [x] Verify synthetic MQTT -> persistence -> SignalR -> invalid PIN rejection -> correct PIN delivery.
- [x] Record browser availability, courier-roster gap, phone deferral and evidence in the existing TaskNote.

## Verification — 2026-11-22

- Backend: 342 passed, 0 failed across all 11 projects, including both new routing regressions (65 integration tests).
- Flutter: 84 passed, 0 failed. Existing widget hit-test warnings remain in the log; this count does not claim a live browser pass.
- Live local verification: 18 selected checks passed, including Keycloak operator auth, unauthenticated rejection, HR driver creation/search, UserAccess Driver-role persistence, shipment dispatch, authenticated SignalR group subscription, MQTT QoS 1 publish/acknowledgement, persisted and broadcast coordinates, incorrect-PIN rejection with unchanged state, and correct-PIN delivery persisted and broadcast.
- Shipment fixture: `OE-BR-66CA6745`, clearly labelled synthetic. No physical delivery or real GPS source was used.
- Evidence: `verification.json`. Runtime logs and the one-off verification driver are retained in private scratch `/tmp/open-ecommerce-delivery-20261122/`; no token, generated password or delivery PIN is included in the durable receipt.
- The first isolated test run exposed missing legacy schemas. Schema-only fixtures and EF migration history were then copied into separate verification databases. Explicit process-level Testing/Development overrides exposed existing environment-dependent test assumptions; the final run used the suite's normal process environment, with Development WebApplicationFactory hosts, and passed. Existing local application databases were not reset.

## Remaining boundaries

- HR Driver creation does not populate Shipping's distinct courier roster. The synthetic shipment was assigned explicitly through the existing API; roster selection is not proven. This bridge is the next functional action.
- Real-phone GPS/MQTT was deferred by Gabriel. Driver-scoped mobile authentication was not tested.
- Personal-browser visual verification was unavailable: two Browser MCP inventory checks showed only app surfaces. Gabriel requested his own browser and no app-browser substitute was used for verification.
- API and static frontend were left running on loopback ports 5000 and 8080; local Keycloak and MQTT were restored. No production deployment, remote push or real fiscal/payment call.
