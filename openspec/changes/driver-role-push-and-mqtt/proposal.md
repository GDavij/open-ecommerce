## Why

Courier location was a method waiting for an HTTP caller, push was not implemented, and Driver existed only as a local profile switcher. The API needs a real MQTT subscriber, Web Push on shipment status changes, and a createable Driver role on the existing collaborator account.

## What Changes

- Shipping subscribes to `couriers/+/location` and maps each JSON message onto `MqttCourierTelemetryService.ProcessMqttTelemetryAsync`. The broker host and port come from `Mqtt:Host` (default `localhost`) and `Mqtt:Port` (default `1883`). There is no new HTTP location poll. A waypoint created on an already tracked shipment is tracked as an insert so the row is stored, then the existing hub broadcast runs.
- `TrackingHub` stays mapped at `/hubs/tracking`. Waypoint saves still broadcast on that hub. Joining the hub still requires `shipping:manage`.
- `POST /api/shipping/v1/device-subscriptions` stores `endpoint`, `p256dh`, `auth`, and `trackingNumber` in the shipping database. The action requires `shipping:deliver`. `GET /api/shipping/v1/device-subscriptions/vapid-public-key` returns the configured public key, or 204 when it is unset, and never returns the private key.
- A shipment status change sends RFC 8030 Web Push with VAPID keys `OpenEcommerce:WebPush:PublicKey` and `OpenEcommerce:WebPush:PrivateKey`. Missing keys skip the send. A waypoint that does not change status does not send. Keys are not written into `appsettings.json`.
- The local Keycloak role set keeps Administrator and adds Driver. `POST /api/human-resources/v1/Collaborators` accepts `role: "Driver"` and the existing UserAccess collaborator create stores it. The 6-digit delivery PIN stays on shipment delivery.

## Capabilities

### New Capabilities

- `driver-role-push-and-mqtt`: MQTT courier location subscription, device push subscriptions, and the Driver role on `shipping:deliver`.

## Impact

- `Core.Modules.Shipping`, `Core.Modules.UserAccess`, `Core.Modules.HumanResources`, `Core.Modules.Shared`, `Core.API` authorization, and the local Keycloak realm export.
- No Flutter, Terraform, vault note, or TaskNote edits. No remote push.
