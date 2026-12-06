# Proposal: Logistics Fulfillment Bridge, Delivery Exceptions, and Courier Manifests

## Context
Open Ecommerce's shipping module provides individual shipment tracking, waypoints, and fiscal intake verification, but lacks three enterprise logistics capabilities:
1. **Event-Driven Fulfillment Bridge:** Automatic creation of shipments when `OrderPaidIntegrationEvent` is published by Ordering.
2. **Delivery Exceptions & Reverse Logistics (*Ocorrências*):** Tracking failed delivery attempts, reason codes (recipient absent, address not located, refused, damaged), SLA attempt count (max 3), and transition to `ReturnedToSender`.
3. **Courier Delivery Manifests (*Romaneios de Carga*):** Batch grouping of shipments assigned to a courier, sequenced delivery stops, batch dispatch, and stop progression.

## Scope
- `Core.Modules.Shared`:
  - Enhance `OrderPaidIntegrationEvent` with optional shipping address properties.
  - Add `DeliveryFailureReason` enum.
  - Add integration events: `ShipmentDeliveryFailedIntegrationEvent`, `ShipmentReturnedToSenderIntegrationEvent`, `DeliveryManifestCreatedIntegrationEvent`, `DeliveryManifestDispatchedIntegrationEvent`.
- `Core.Modules.Shipping`:
  - Domain: `DeliveryManifest` and `DeliveryManifestStop` entities, `DeliveryManifestStatus` enum, `DeliveryFailureReason` enum.
  - Update `Shipment`: `DeliveryAttemptsCount`, `LastDeliveryFailureReason`, `LastDeliveryFailureNotes`, `DeliveryProofPhotoUrl`, `RecordDeliveryAttemptFailed()`.
  - Application: `OrderPaidFulfillmentConsumer`, `DeliveryFailureHandlers`, `DeliveryManifestHandlers`.
  - API: `DeliveryManifestsController`, update `ShipmentsController` with `/failure` endpoint.
- `Core.Modules.Audit`:
  - Consume new shipping integration events into the immutable audit ledger.
- `Tests`:
  - Unit tests in `Core.Modules.Shipping.Tests`.
  - Architecture tests and E2E journey tests.
