# Tasks: Add AWS Textract OCR Integration & Fiscal Domain Service

- [x] 1. AWS Textract Schema & Object Parser <!-- id: 1 -->
  - [x] Add Textract Expense and Block schema models in `Infrastructure/Ocr/AwsTextract/Models` <!-- id: 1.1 -->
  - [x] Implement `AwsTextractSchemaParser` for object deserialization and field mapping <!-- id: 1.2 -->

- [x] 2. Domain Models & Contracts <!-- id: 2 -->
  - [x] Add `FiscalRuleSeverity`, `FiscalValidationRuleReport`, and `FiscalValidationResult` in `Domain/Models` <!-- id: 2.1 -->
  - [x] Define `IFiscalOcrIntegrationService` and `IFiscalDomainService` in `Domain/Contracts/Services` <!-- id: 2.2 -->

- [x] 3. Services Implementation & Refactoring <!-- id: 3 -->
  - [x] Implement `FiscalDomainService` with SEFAZ Modulo 11, CNPJ/CPF, tax harmony, and confidence rules <!-- id: 3.1 -->
  - [x] Implement `FiscalOcrIntegrationService` utilizing `AwsTextractSchemaParser` and replace `SimulatedFiscalIntelligenceService` <!-- id: 3.2 -->
  - [x] Update `FiscalAuditHandler` and `FiscalInvoicesController` to leverage `IFiscalDomainService` and `IFiscalOcrIntegrationService` <!-- id: 3.3 -->
  - [x] Update dependency injection in `DependencyInjection.cs` <!-- id: 3.4 -->

- [x] 4. Tests & Verification <!-- id: 4 -->
  - [x] Add unit tests for `AwsTextractSchemaParser` in `Core.Modules.Invoicing.Tests` <!-- id: 4.1 -->
  - [x] Add unit tests for `FiscalDomainService` business rules in `Core.Modules.Invoicing.Tests` <!-- id: 4.2 -->
  - [x] Run full `dotnet test` suite and `Core.Architecture.Tests` <!-- id: 4.3 -->
  - [x] Run `flutter test` to ensure zero regressions <!-- id: 4.4 -->
