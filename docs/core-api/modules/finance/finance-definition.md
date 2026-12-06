# Finance Module Definition

The **Finance Module** manages corporate budget allocations, restock procurement clearance authorizations, and vendor invoice settlements.

---

## 🎯 Purpose & Scope

The Finance bounded context acts as the fiscal control layer for procurement and supplier commitments:
1. **Fiscal Budget Tracking:** Manages allocated, committed, and spent capital per department/fiscal year.
2. **Restock Clearance Authorization:** Evaluates restock replenishment orders requested by warehouse stock managers against available budget limits.
3. **Event-Driven Approval Dispatch:** Publishes `RestockOrderApprovedIntegrationEvent` or `RestockOrderDeniedIntegrationEvent` to unblock procurement fulfillment in Stock.
4. **Vendor Invoice Settlement:** Records incoming vendor invoices, validates amounts against purchase orders, and records payment settlements.

---

## 🏛️ Domain Model

### `Budget`
Aggregate root:
- `Id`: Budget GUID.
- `FiscalYear`: Year of allocation.
- `Department`: Department code (e.g. `Stock`, `Logistics`).
- `TotalAllocated`: Total sanctioned budget.
- `CommittedAmount`: Funds reserved for approved but unfulfilled restock orders.
- `SpentAmount`: Funds paid to vendor invoices.
- `RemainingBudget`: Computed as `TotalAllocated - (CommittedAmount + SpentAmount)`.

### `PurchaseAuthorization`
Entity:
- `Id`: Authorization GUID.
- `RestockOrderId`: Linked procurement order in Stock.
- `RequestedAmount`: Total expected supplier cost.
- `Status`: `AuthorizationStatus` (`Pending = 1`, `Approved = 2`, `Denied = 3`).
- `DecisionByCollaboratorId`: Finance manager issuing clearance.
- `DecisionNotes`: Reason for approval or denial.
- `DecisionAtUtc`: UTC timestamp.

### `VendorInvoice`
Entity:
- `Id`: Invoice GUID.
- `SupplierId`: Linked supplier vendor.
- `RestockOrderId`: Associated procurement order.
- `InvoiceNumber`: Vendor reference code.
- `Amount`: Total invoice amount.
- `Status`: `InvoiceStatus` (`Pending = 1`, `Approved = 2`, `Paid = 3`, `Disputed = 4`).
- `DueDate`: Payment due date.
- `PaidAtUtc`: Payment execution timestamp.

---

## 🌐 API Surface

- `POST /api/finance/v1/FinanceAuthorizations/{restockOrderId}/approve`: Approve restock replenishment order and publish approval event.
- `POST /api/finance/v1/FinanceAuthorizations/{restockOrderId}/deny`: Deny restock replenishment order with reason and publish denial event.
- `GET /api/finance/v1/FinanceBudgets`: Query departmental budgets and remaining clearance headroom.
- `GET /api/finance/v1/FinanceInvoices`: List and filter vendor invoices.
- `POST /api/finance/v1/FinanceInvoices/{id}/pay`: Settle vendor invoice and update spent budget.
