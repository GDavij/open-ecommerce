# Tasks: Logistics Fulfillment Bridge, Delivery Exceptions, and Courier Manifests

- [x] 1. Shared Messaging Contracts <!-- id: 1 -->
  - [x] Update `OrderPaidIntegrationEvent` with optional address parameters <!-- id: 1.1 -->
  - [x] Add `DeliveryFailureReason` in `Core.Modules.Shared` <!-- id: 1.2 -->
  - [x] Add `ShipmentDeliveryFailedIntegrationEvent` & `ShipmentReturnedToSenderIntegrationEvent` <!-- id: 1.3 -->
  - [x] Add `DeliveryManifestCreatedIntegrationEvent` & `DeliveryManifestDispatchedIntegrationEvent` <!-- id: 1.4 -->

- [x] 2. Autonomous Fulfillment Bridge (`OrderPaid` -> `Shipment`) <!-- id: 2 -->
  - [x] Update `CheckoutOrderCommandHandler` in Ordering to pass address fields <!-- id: 2.1 -->
  - [x] Create `OrderPaidFulfillmentConsumer` in `Core.Modules.Shipping.Application.Consumers` <!-- id: 2.2 -->

- [x] 3. Delivery Exceptions & Reverse Logistics <!-- id: 3 -->
  - [x] Update `Shipment` aggregate with attempt counters, failure reasons, and `RecordDeliveryAttemptFailed` <!-- id: 3.1 -->
  - [x] Add `RecordDeliveryFailureCommand`, validator, and handler <!-- id: 3.2 -->
  - [x] Expose `POST /api/shipping/v1/Shipments/{id}/failure` in `ShipmentsController` <!-- id: 3.3 -->

- [x] 4. Courier Manifest (*Romaneio de Carga*) Aggregate & Endpoints <!-- id: 4 -->
  - [x] Create `DeliveryManifest` and `DeliveryManifestStop` entities <!-- id: 4.1 -->
  - [x] Update `ShippingContext` with EF Core mappings <!-- id: 4.2 -->
  - [x] Implement commands, handlers, and queries for Manifests <!-- id: 4.3 -->
  - [x] Create `DeliveryManifestsController` <!-- id: 4.4 -->

- [x] 5. Audit Consumers & Outbox Integration <!-- id: 5 -->
  - [x] Register consumers for new shipping events in `Core.Modules.Audit` <!-- id: 5.1 -->

- [x] 6. Verification & Test Suite <!-- id: 6 -->
  - [x] Unit tests for Manifests and Delivery Failure in `Core.Modules.Shipping.Tests` <!-- id: 6.1 -->
  - [x] E2E integration test journey in `Core.Integration.Tests` <!-- id: 6.2 -->
  - [x] Run full test suites (`dotnet test` & `flutter test`) <!-- id: 6.3 -->
