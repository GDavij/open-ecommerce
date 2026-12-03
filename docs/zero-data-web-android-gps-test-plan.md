# Open Ecommerce — Zero-data Web, Android and GPS acceptance plan

Status: planned, not executed.

This plan defines a clean-room acceptance run for the Open Ecommerce platform. It is intentionally separate from the existing showcase captures and from the local demo profile flow. The run must begin with empty business databases and must create only the records needed by the test journey.

## Non-negotiable test invariants

1. Start an isolated Podman project and isolated volumes. Do not reuse the current local application volumes.
2. Do not pass `--seed` and do not set `SEED_DATABASE=true`.
3. Do not build Flutter with `OPEN_ECOMMERCE_DEMO_PROFILES=true`.
4. Do not run `scripts/security/provision-demo-profiles.py`.
5. Do not start `services/digital-twin-simulator` or `services/scenario-doubles`.
6. Do not publish a synthetic waypoint, use a GPS mock server, add a timer-based location source, or reuse a seeded shipment in the real GPS track.
7. Use the real Flutter `GeolocatorPositionSource`, real API persistence, and the real MQTT seam where the phone path is being tested. The existing publisher is allowed to fall back from MQTT to the authenticated HTTP waypoint endpoint; the evidence must record which path actually succeeded.
8. Keep the current local stack and data untouched until Gabriel explicitly starts this isolated run.

The Keycloak realm import contains one development Administrator identity so that the platform can be entered. That identity is infrastructure bootstrap, not business fixture data. No customer, driver, product, order, shipment, hub, invoice, audit or operational record may exist at the empty-state gate.

The `AnnualTaxRateSyncWorker` currently writes current-year state-rate reference rows on API startup. For a strict physical-zero database run, either disable that worker through an explicit test-only runtime switch before execution, or record `state_tax_rates` as the only allowed reference table and exclude it from the transactional-empty assertion. Do not call the tax-rate sync endpoint during the GPS track.

## Clean-room bootstrap

Run the following only after recording the current Podman projects, containers and volumes. Never use `down --volumes` against the existing project.

```sh
cd apis/OpenEcommerceCore

# Use an isolated project name and confirm its volumes before starting it.
podman compose -p oe-zero-data config
podman compose -p oe-zero-data up -d dev-postgres-db rabbit-mq azurite-emulator keycloak dev-api
podman ps --filter label=io.podman.compose.project=oe-zero-data
```

The actual host ports must be written into the run manifest before the frontend starts. If the existing stack is still using the canonical ports, stop only that Open Ecommerce project (without deleting its volumes) or use a reviewed port override. Do not stop unrelated MCP, Codex, Obsidian or other-project processes.

Start the Flutter web build without the demo flag and open the Android project in Android Studio using **Android Local Demo** only when the Android run is explicitly ready. The label is retained for the current launch configuration; the clean-room identity/data rules in this document override its historical demo wording and require a normal signed-in account or a separately reviewed clean test identity.

Before the first business write, capture:

- `GET /healthz`, `/metrics` and `/swagger/v1/swagger.json`;
- `GET /api/system/v1/Database/status` as the administrative account;
- read-only counts for every module database, excluding schema history and outbox/infrastructure tables;
- an empty-state screenshot for Web and the Android app;
- the run manifest: date, commit, Podman project, URLs, device ID, build flags, simulator status and screenshot directory.

The existing `/api/system/v1/Database/reset` endpoint is not the clean-room mechanism: it purges only Shipping, Invoicing, Ordering and Stock. It does not prove that HR, Customers, Finance, UserAccess or Audit are empty. Fresh isolated volumes plus the read-only inventory gate are the source of truth.

## Test case matrix

| ID | Surface | Case | Expected result | Evidence |
|---|---|---|---|---|
| ZD-00 | Host/Podman | Isolated project and volumes | Only `oe-zero-data` resources are used; existing data remains stopped/preserved | manifest + terminal receipt |
| ZD-01 | API | Empty transactional state | Every operational table is empty before the first write; no seeded shipment/hub/product/order exists | status JSON + SQL count receipt |
| ZD-02 | API | Readiness and observability | Health is OK, metrics respond, OpenAPI loads, no simulator or scenario-double process is active | `ZD-02-stack-health.png` |
| ZD-03 | Web | Normal account sign-in | Provider login returns the issuer-backed account; no local profile chooser or demo token replaces it | `ZD-03-web-sign-in.png` |
| ZD-04 | Web | Administrator ceiling | Administrator sees Administration only; business menus and business policies return denied/hidden | `ZD-04-web-admin-boundary.png` |
| ZD-05 | Web | Customer empty storefront | Customer sees an empty catalogue/cart/order state and cannot access staff, fleet or audit surfaces | `ZD-05-web-customer-empty.png` |
| ZD-06 | Web | Courier empty assignment | Courier sees no assigned shipment and no GPS session starts without an assignment | `ZD-06-web-courier-empty.png` |
| ZD-07 | Web/API | Create one real catalogue item | Product, brand/measure data are created through supported application/API paths; no seed helper is used | request receipt + `ZD-07-web-catalogue.png` |
| ZD-08 | Web/API | Create one real driver | HR creates a Driver and the integration event provisions the Shipping courier identity; no demo profile is fabricated | redacted API receipt + `ZD-08-web-driver.png` |
| ZD-09 | Web/API | Create one real customer | Customer account/address is created through the normal account path; ownership is tied to the signed email | redacted API receipt |
| ZD-10 | Web/API | Create one real cart and checkout | Customer buys the created item; stock reservation, payment scenario and order persistence use the real local implementations; no scenario-double flag | `ZD-10-web-checkout.png` + order receipt |
| ZD-11 | Web/API | Create and assign one shipment | The real shipment is created from the order and assigned to the created courier; it starts undelivered | `ZD-11-web-shipment-assigned.png` |
| ZD-12 | Android emulator | App connectivity and permissions | App reaches the isolated API/issuer, requests foreground location, and reports denied/disabled location without writing a waypoint | `ZD-12-android-permission.png` |
| ZD-13 | Android emulator | Franca/SP simulated device location | The emulator location is explicitly labelled simulation; a Franca point (approximately `-20.5386, -47.4008`) is supplied through Android's location controls, not through application fixtures | `ZD-13-android-franca.png` |
| ZD-14 | Android emulator | Real app GPS publish | `GeolocatorPositionSource` produces fixes; the phone publisher sends `couriers/{courierId}/location` through MQTT or its authenticated HTTP fallback; the API persists the waypoint | redacted MQTT/API receipt + `ZD-14-android-live-waypoint.png` |
| ZD-15 | Web | Operator tracking view | Web subscribes to the real shipment stream and renders the persisted last location/route; it does not generate courier GPS | `ZD-15-web-live-tracking.png` |
| ZD-16 | Web/Android | Reload and reconnect | Reloading both clients recovers the same shipment status and route history; reconnect does not duplicate a point unexpectedly | before/after screenshots + route count |
| ZD-17 | Android/Web | Delivery PIN negative path | Wrong or missing PIN returns 400 and leaves the shipment undelivered; no valid PIN is saved in evidence | `ZD-17-pin-rejected.png` |
| ZD-18 | Android/Web | Delivery PIN success | The real courier completes delivery with the valid one-time test PIN; telemetry stops and the persisted status is Delivered | `ZD-18-delivery-complete.png` |
| ZD-19 | API/security | Ownership and role denials | Customer cannot read staff/fleet data; courier cannot read another courier's shipment; Administrator cannot bypass business policies | redacted status matrix |
| ZD-20 | Android | Connectivity failure | Disable network or broker, observe the documented error/retry/fallback, restore connectivity, then confirm no phantom waypoint was persisted | `ZD-20-android-offline.png` + logs |
| ZD-21 | Teardown | Clean stop and evidence | Stop only the isolated project; archive receipts/screenshots; do not delete the existing local project or volumes | teardown receipt |

## GPS rules by surface

### Physical Android phone (authoritative GPS acceptance)

Use the Xiaomi when available. Enable Developer options and USB debugging, authorise ADB, map only the required API and issuer ports with `adb reverse`, and grant precise foreground location. The phone's `GeolocatorPositionSource` is the source of truth. Do not inject coordinates, use a test `DevicePositionSource`, or run the Digital Twin for this acceptance.

### Android emulator (transport and UI acceptance)

The emulator's Extended Controls location panel is a platform-level simulated device position. It is useful for repeatable transport/UI validation and for the Franca/SP rehearsal, but it must be labelled **emulator-simulated location**. It is not evidence of physical GPS accuracy. The business records, API, broker and database remain real.

### Flutter Web (observer and permission acceptance)

The browser courier preview joins tracking and observes the server stream. In normal browser mode it does not start native device GPS collection. Web tests therefore validate empty states, permissions/error presentation, live rendering, reload/reconnect and ownership; they must not claim a real phone GPS result.

## Screenshot and receipt policy

Create a run folder outside the repository or under an explicitly ignored evidence directory, for example `zero-data-evidence/<run-id>/`. Use the IDs above as filenames. Every screenshot must show the surface, current workspace and relevant state without access tokens, passwords, delivery PINs, personal addresses or complete private identifiers. Save redacted JSON/HTTP receipts beside the images; never commit raw bearer tokens or Keycloak credentials.

The minimum sign-off set is `ZD-01`, `ZD-02`, `ZD-04`, `ZD-05`, `ZD-06`, `ZD-11`, `ZD-13`, `ZD-14`, `ZD-15`, `ZD-17` and `ZD-18`. A missing physical-phone run is reported as pending, not replaced by an emulator claim.

## Exit criteria

The run is complete only when the empty-state gate, real-record creation, role boundaries, Android permission/GPS path, persisted waypoint, live Web observer, reconnect, PIN negative/positive paths and screenshot receipts are all green. A seeded showcase capture, demo-profile session, Digital Twin tick, scenario-double response or synthetic waypoint cannot satisfy the real GPS acceptance.

After sign-off, stop the isolated Podman project and leave the existing local stack/data in the state found before the run. Any future reset or volume deletion requires a separate explicit instruction.
