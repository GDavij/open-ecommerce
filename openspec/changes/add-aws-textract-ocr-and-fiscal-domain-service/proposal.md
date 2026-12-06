# Change: Add AWS Textract OCR Integration & Fiscal Domain Service

## Context & Motivation
Brazilian fiscal documents (NF-e Modelo 55 / DANFE) require both optical character recognition and rigorous domain business rule validation.
Rather than training a custom, brittle ML vision model from scratch, enterprise logistics platforms leverage managed perception foundation models (AWS Textract `AnalyzeExpense` / `AnalyzeDocument`) paired with a strict typed schema parser and pure C# domain services for business rules.
This change replaces simulated naming (`SimulatedFiscalIntelligenceService`) with production-grade `FiscalOcrIntegrationService` and introduces `FiscalDomainService` for deterministic business validation.

## Scope of Changes
1. **AWS Textract Schema & Object Parser**:
   - Strongly-typed C# models representing AWS Textract's `AnalyzeExpense` (SummaryFields, LineItemGroups) and `AnalyzeDocument` (Blocks, KeyValueSets) schemas.
   - `AwsTextractSchemaParser` for extracting 44-digit NF-e keys, CNPJ/CPF, item tables, tax values, and field confidence metrics.
2. **Fiscal OCR Integration Service**:
   - `FiscalOcrIntegrationService` implementing `IFiscalOcrIntegrationService` and `IFiscalDocumentIntelligenceService`.
   - Standardized OCR extraction pipeline with AWS Textract schema parsing.
3. **Fiscal Domain Service**:
   - `FiscalDomainService` implementing `IFiscalDomainService`.
   - Business rule enforcement:
     - `RULE-SEFAZ-001`: 44-digit Modulo 11 access key check digit.
     - `RULE-CNPJ-002`: Brazilian CNPJ / CPF mathematical check-digit algorithms.
     - `RULE-TAX-003`: Tax balance ($\text{ICMS} + \text{PIS} + \text{COFINS} + \text{DIFAL} = \text{Total Taxes} \pm \text{R\$} 0.02$).
     - `RULE-ITEMS-004`: Line item arithmetic sum verification.
     - `RULE-CONF-005`: OCR confidence threshold gate ($\ge 0.90$).
     - `RULE-CFOP-006`: Interstate vs Intrastate CFOP alignment.
     - Reconciliation against registered `FiscalInvoice` records.
4. **Clean Refactoring**:
   - Deprecate `SimulatedFiscalIntelligenceService` in favor of `FiscalOcrIntegrationService` and `FiscalDomainService`.
   - Update DI and existing handlers (`FiscalAuditHandler`, `FiscalInvoicesController`).
   - Add comprehensive unit and integration tests.
