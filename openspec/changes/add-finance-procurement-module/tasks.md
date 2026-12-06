## 1. Project Setup
- [x] 1.1 Create `Core.Modules.Finance` project and EF Core `FinanceContext`
- [x] 1.2 Model `Budget`, `PurchaseAuthorization`, and `VendorInvoice` entities
- [x] 1.3 Generate initial EF Core migration for Finance

## 2. Handlers & Controllers
- [x] 2.1 Implement `ApproveRestockOrderCommand` and `DenyRestockOrderCommand`
- [x] 2.2 Implement `RegisterVendorInvoiceCommand` and `PayVendorInvoiceCommand`
- [x] 2.3 Expose `FinanceAuthorizationsController` and `FinanceInvoicesController`
- [x] 2.4 Add `RestockOrderApprovedIntegrationEvent` and `RestockOrderDeniedIntegrationEvent` to Shared

## 3. Tests
- [x] 3.1 Unit tests for budget threshold checks and authorization status transitions
