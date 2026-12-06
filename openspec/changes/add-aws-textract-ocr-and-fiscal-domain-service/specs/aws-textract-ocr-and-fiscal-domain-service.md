# Specification: AWS Textract OCR Integration & Fiscal Domain Service

## 1. Domain Entities & Models
- Strict compliance with `OE-DOMAIN-001` (no `DTO` or `Entity` suffixes in pure domain names).
- `FiscalRuleSeverity`: Enum (`Error`, `Warning`, `Information`).
- `FiscalValidationRuleReport`: Record capturing individual rule evaluation results.
- `FiscalValidationResult`: Record capturing composite business validation status, confidence score, and rules list.

## 2. Infrastructure: AWS Textract Schema & Object Parser
Namespace: `Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract`
- Models:
  - `TextractExpenseResponse`: Root container for `ExpenseDocuments`.
  - `TextractExpenseDocument`: Contains `SummaryFields` and `LineItemGroups`.
  - `TextractExpenseField`: Contains `Type` (`TextractExpenseType`), `LabelDetection`, `ValueDetection`, and `PageNumber`.
  - `TextractLineItemGroup`: Contains `LineItems` with individual line-item expense fields.
  - `TextractBlockResponse`: Root container for raw blocks.
  - `TextractBlock`: Block representation (`BlockType`, `Text`, `Confidence`, `Relationships`, `EntityTypes`).
- Parser:
  - `AwsTextractSchemaParser`:
    - `TryParseExpense(string json, out ExtractedFiscalDocument document)`: Deserializes Textract expense JSON and maps fields.
    - `TryParseBlocks(string json, out ExtractedFiscalDocument document)`: Deserializes Textract block JSON with key-value relationship resolution.
    - `ParseOrExtract(string rawContent)`: Intelligently handles raw Textract JSON, structured payloads, or text fallback.

## 3. Services: OCR Integration & Domain Business Rules
- `IFiscalOcrIntegrationService`:
  - `Task<ExtractedFiscalDocument> ExtractFiscalDocumentAsync(string documentContent, string? provider = null, CancellationToken cancellationToken = default)`
- `IFiscalDomainService`:
  - `FiscalValidationResult ValidateDocument(ExtractedFiscalDocument extracted, FiscalInvoice? existingInvoice = null)`
- `FiscalOcrIntegrationService`:
  - Ingests document content, executes `AwsTextractSchemaParser`, and outputs normalized `ExtractedFiscalDocument`.
- `FiscalDomainService`:
  - Executes deterministic SEFAZ Modulo 11 check digit verification, CNPJ/CPF validation, tax arithmetic cross-checks, and invoice reconciliation.

## 4. Verification Criteria
- 100% pass on all existing 214+ backend tests and architecture rules (`Core.Architecture.Tests`).
- Unit tests validating AWS Textract schema parsing for both Expense and Block formats.
- Unit tests validating each fiscal business rule in isolation.
