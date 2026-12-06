# shipping-and-tracking Specification

## Purpose
Specification of last-mile delivery logistics, parcel dispatch, courier assignment, GPS waypoint telemetry ingestion, and real-time shipment tracking over WebSockets (SignalR) for Open Ecommerce.

## Requirements

### Requirement: Shipment Lifecycle Management
The system SHALL create and manage parcel shipments linked to confirmed customer orders, assigning a unique tracking code (e.g. `OE-BR-XXXXXXXXX`).

#### Scenario: Dispatch shipment
- **WHEN** `POST /api/shipping/v1/Shipments` is called with:
  - `OrderId`: valid identifier of an approved customer order
  - `CarrierName`: name of logistics provider or internal courier
  - `RecipientAddress`: delivery address snapshot
- **THEN** a `Shipment` record is created in status `Preparing`
- **AND** a unique alphanumeric tracking code is generated
- **AND** `ShipmentCreatedIntegrationEvent` is published

### Requirement: Real-Time Waypoint Telemetry Ingestion
The system SHALL ingest high-frequency GPS telemetry coordinates (`Latitude`, `Longitude`, `Speed`, `Heading`, `RecordedAt`) emitted by couriers or driver mobile clients.

#### Scenario: Telemetry ingestion and live broadcast
- **WHEN** `POST /api/shipping/v1/Shipments/{id}/waypoints` is invoked with courier coordinates
- **THEN** the waypoint is appended to the shipment's route history
- **AND** the coordinate is immediately broadcast over SignalR `/hubs/tracking` to clients subscribed to the shipment group
- **AND** the shipment's last known location and ETA are updated

### Requirement: Delivery Status Progression & Proof
The system SHALL transition shipment status through `Preparing` -> `Dispatched` -> `InTransit` -> `OutForDelivery` -> `Delivered` or `Failed`.

#### Scenario: Mark delivered with proof
- **WHEN** `POST /api/shipping/v1/Shipments/{id}/deliver` is invoked with recipient signature confirmation or verification code
- **THEN** the shipment status is updated to `Delivered` with timestamp
- **AND** `ShipmentDeliveredIntegrationEvent` is published to notify `Ordering` and `Audit`

## Data Model & Entities
- `Shipment`: Root aggregate (Id, OrderId, TrackingNumber, Status, CarrierName, EstimatedDeliveryTime, DeliveredAt, RecipientAddress).
- `Waypoint`: Value entity / time-series coordinate (Id, ShipmentId, Latitude, Longitude, Speed, Heading, RecordedAt).
- `Courier`: Courier identity and contact info (Id, Name, VehiclePlate, PhoneNumber, IsActive).
