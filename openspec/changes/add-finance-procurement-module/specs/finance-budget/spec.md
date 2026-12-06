## ADDED Requirements

### Requirement: Restock Order Financial Clearance
The system SHALL support review, budget verification, and approval/denial of procurement restock orders via `/api/v1/finance/authorizations`.

#### Scenario: Buying manager approves restock order
- **WHEN** an authorized Finance buying manager calls `POST /api/v1/finance/authorizations/{restockOrderId}/approve`
- **AND** the procurement amount does not exceed the available sector budget
- **THEN** a `PurchaseAuthorization` record is created with status `Approved`
- **AND** `RestockOrderApprovedIntegrationEvent` is published
- **AND** the allocated budget is reserved

#### Scenario: Buying manager denies restock order
- **WHEN** `POST /api/v1/finance/authorizations/{restockOrderId}/deny` is called with a rejection reason
- **THEN** status is marked `Denied` and `RestockOrderDeniedIntegrationEvent` is published

### Requirement: Supplier Invoicing and Settlement
The system SHALL record vendor invoices and process settlements via `/api/v1/finance/invoices`.

#### Scenario: Pay vendor invoice
- **WHEN** `POST /api/v1/finance/invoices/{id}/pay` is executed
- **THEN** payment date and reference are recorded, and status updates to `Paid`
