## Why
Documentation in `Core.Modules.Stock` references a "Buying Manager from the Finances Module" who must authorize restock orders and manage supplier settlement. However, the Finance module was never created. Procurement restock orders cannot be approved or paid.

## What Changes
- Create `Core.Modules.Finance` as an autonomous bounded context with its own database (`finance-postgres-db`).
- Entities:
  - `CostCenter` / `Budget`: Monthly procurement budget allocations and spend tracking.
  - `PurchaseAuthorization`: Approval records for restock orders submitted by Stock managers.
  - `VendorInvoice`: Invoices received from suppliers, payment due dates, and settlement status.
- API Endpoints at `/api/v1/finance`:
  - `GET /budgets`: view current budget and burn rate.
  - `POST /authorizations/{restockOrderId}/approve`: buying manager budget approval.
  - `POST /authorizations/{restockOrderId}/deny`: buying manager budget rejection.
  - `GET /invoices` & `POST /invoices/{id}/pay`: supplier invoice settlement.
- Events: Publishes `RestockOrderApprovedIntegrationEvent` and `RestockOrderDeniedIntegrationEvent` for Stock to consume.

## Capabilities
### New Capabilities
- `finance-budget`: procurement budget management, restock order financial authorization, and supplier invoice settlement.

### Modified Capabilities
- `finance-budget`: closes the missing Finance module gap.

## Impact
New project `Core.Modules.Finance`, `FinanceContext`, new PostgreSQL database, migrations, and registrations in `Program.cs`.
