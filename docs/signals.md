# Signals

2026-11-18. Status only. Nothing in this note was committed. Agent offload: `docs/offload-2026-11-18.md`.

## Location

- Courier screen reads device GPS through `geolocator`. The local movement timer is gone. No mock GPS server.
- Driver phones keep one MQTT session and publish `couriers/{courierId}/location` to the broker on port 1883. The broker is the existing RabbitMQ with the MQTT plugin. Credentials come from the environment, not from source. If that session cannot connect, the fix is stored with `POST /api/shipping/v1/Shipments/{id}/waypoints`.
- RabbitMQ was recreated on 2026-11-18 without removing `rabbitmq-data`. Port 1883 is listening, `rabbitmq_mqtt` 4.0.9 is running, and the container is healthy. The API process that started at 15:35 was built before `CourierLocationSubscriber`, so it does not consume that topic. No phone has connected.
- The browser cockpit is not the driver radio. It uses the waypoint route.
- EventBridge as an HTTP-to-MQTT bridge is a later idea, not this path.
- The logistics digital twin still polls `http://localhost:5050/api/status` for simulator status. That poll is not the courier position.

## Realtime and notifications

- API SignalR hub: `/hubs/tracking`, policy `shipping:manage`. The logistics screen joins the selected shipment. The driver phone does not join. It publishes MQTT.
- API also exposes shipment telemetry as SSE. The logistics screen uses the SignalR hub, not the SSE stream.
- Push: the API stores a subscription at `POST /api/shipping/v1/device-subscriptions` and sends on a status change. In Development, when no VAPID keys are configured, the API generates a pair in memory and does not write it to source. The logistics screen has Enable status alerts, which registers `web/push-sw.js` in the browser. A phone build returns a clear message instead. The process already listening on port 8080 was started before this button, so that live page does not have it yet.

## Driver and PIN

- Delivery PIN is implemented. Each shipment gets a 6-digit code. The web dialog posts it. The API rejects a mismatch.
- The profile switcher has a Create driver action. It posts `role: Driver` to `POST /api/human-resources/v1/Collaborators` with phone, age, password, a one-year Human Resources contract, and salary above 1100. A local profile is added only when that call succeeds. `flutter test test/driver_create_body_test.dart` passed. The live create was not exercised. The built-in courier profile remains. The 6-digit PIN is unchanged.

## AWS

- Planned shape is in `docs/infrastructure/production-architecture.md`.
- CloudFront, S3 for the Flutter web build, ECS on Fargate with scale-to-zero, no load balancer, Aurora Serverless Postgres, Amazon MQ for RabbitMQ.
- Terraform is in `infra/terraform/`. `terraform validate` passed. Nothing applied. No load balancer.
- Open limits: Fargate does not wake itself from zero. Aurora Serverless v2 does not pause to zero.

## Mocks and browser tests

- Feature flags force payment, logistics, and finance doubles. The flag wins over the SQLite row. Forcing stays off outside Development and Testing. Neither double calls a provider.
- Flag test passed on the real database: payment, logistics, and finance forced by headers with no scenario row.
- Playwright web test: dashboard and the main flows, plus the local feature flags against the three doubles. Last run 2026-11-18 17:10: 2 passed in 15.9s. The flag test called the doubles directly. It did not check out through the API. Flutter web, not a device emulator.
- Full .NET suite on 2026-11-18: 340 passed, 0 failed. The existing shipping database gained `device_subscriptions` on startup because `EnsureCreated` does not alter a database that already exists. Nothing was committed.

## Console errors fixed

These showed in the passing Playwright run and were then fixed. The dashboard test was run again and they were gone.

- Two `ERR_CONNECTION_REFUSED`: logistics map polls port 5050 twice. The digital twin simulator was not running. It now serves `/api/status`.
- `GET /api/finance/v1/Treasury` 500: `TreasuryHandlers` was missing from Wolverine discovery.
- `GET /api/finance/v1/TaxGuides` 500: same handler, `ListTaxGuidesQuery`.
- `GET /api/showcase/v1/restock-orders` 500: restock and supplier handlers are internal, so Wolverine never saw them. The list now calls them through public interfaces.

WebGL software-fallback warnings were left as they are.

## 2026-11-22 — Workspace profile separation

This supersedes the earlier profile-switcher driver-creation note. Thirteen explicit profiles now cover the app. Administrator has administration only; the customer owns B2C Storefront and the courier owns Courier Cockpit. Local demo switching uses separate Keycloak accounts and is opt-in through a build flag. Driver registration moved to Human Resources and does not manufacture a signed-in account. Couriers receive only issuer-assigned parcels, without recipient PINs; the browser receives tracking without starting device GPS. Audit query routing and its initially absent ledger schema were restored for the Auditor workspace. See `security/workspace-profiles.md` and `openspec/changes/separate-workspace-profiles` for the matrix and verification evidence.


## 2026-11-22 — Browser account sessions

Normal builds now start at a sign-in gateway. The public browser client uses authorization code and PKCE through the provider page; the API describes the authenticated account at `/api/system/v1/Session`. Its assigned role governs the workspace, normal sessions lock the demo chooser, and sign-out clears local state. The optional demonstration is a separate explicit entry. Session restoration, refresh, rejected credentials and logout are checked locally; production deployment, account lifecycle automation and native-phone sign-in remain outside this slice. See `security/workspace-profiles.md` and `openspec/changes/add-browser-account-sign-in`.
