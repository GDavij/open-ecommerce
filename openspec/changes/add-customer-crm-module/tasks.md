## 1. Project Setup
- [x] 1.1 Create `Core.Modules.Customers` project and add project references to Shared
- [x] 1.2 Define `Customer`, `CustomerAddress`, and `CustomerInteraction` entities
- [x] 1.3 Create `CustomersContext` and generate initial EF Core migration

## 2. Handlers & Controllers
- [x] 2.1 Implement `GetCustomerProfileQuery` and `UpdateCustomerProfileCommand`
- [x] 2.2 Implement `AddCustomerAddressCommand` and address queries
- [x] 2.3 Implement staff CRM commands (`SearchCustomersQuery`, `LogCustomerInteractionCommand`)
- [x] 2.4 Add `CustomerCreatedConsumer` listening to `ClientCreatedIntegrationEvent`
- [x] 2.5 Expose `CustomersController` and register in `Core.API/Program.cs`

## 3. Tests
- [x] 3.1 Unit tests for customer interaction logging and address validation
