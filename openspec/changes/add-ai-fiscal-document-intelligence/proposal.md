# Change: Add AI Fiscal Document Intelligence & Audit Reconciliation

## Why
Enterprises operating under Brazilian tax compliance (SPED, SEFAZ, NF-e) face substantial fiscal fraud and audit exposure from discrepancies between physical scanned paper documents (DANFE) and SEFAZ digital authorized records. Manual cross-validation of complex multi-state taxes (ICMS, DIFAL, PIS, COFINS) is slow and error-prone.

By introducing an **Intelligent Document Processing (IDP) & Fiscal Reconciliation Engine** with an extensible cloud AI seam (AWS Textract / Azure Document Intelligence) and deterministic local verification, Open Ecommerce provides:
1. Automated OCR and structured entity extraction for Brazilian fiscal documents (DANFE / NF-e).
2. Deep mathematical reconciliation: Modulo 11 access key validation, tax rate consistency checks, and line-item delta threshold verification.
3. Multi-tier classification: `VerifiedMatch`, `DiscrepancyDetected`, `SuspectedFraudOrInvalidKey`, and `AnomalousTaxRate`.
4. Cross-module Wolverine outbox integration publishing immutable compliance records to `Core.Modules.Audit`.
5. Full-stack Flutter UI visualization: side-by-side OCR vs SEFAZ field comparisons, AI confidence scoring, and one-click reconciliation certificates.

## What Changes
- Add `Core.Modules.Invoicing.Domain.Entities.FiscalAudit` and `FiscalAuditStatus` enum.
- Add `IFiscalDocumentIntelligenceService` port and `SimulatedFiscalIntelligenceService` adapter supporting AWS Textract and Azure Document Intelligence emulation.
- Add CQRS commands, queries, validators, and handlers: `AuditFiscalDocumentCommand`, `AnalyzeFiscalDocumentCommand`, and `GetFiscalInvoiceAuditsQuery`.
- Configure EF Core persistence in `InvoicingContext` for `fiscal_audits`.
- Expose RESTful endpoints in `FiscalInvoicesController`.
- Define `FiscalDocumentAuditedIntegrationEvent` in `Core.Modules.Shared` and wire audit logging in `Core.Modules.Audit`.
- Implement Flutter models, API client methods, and `FiscalAuditDialog` in `apps/open_ecommerce_front`.
- Add unit, architecture, and integration tests across backend and frontend.

## Capabilities
### New Capabilities
- `ai-fiscal-document-intelligence`: Automated document OCR extraction, confidence scoring, Brazilian fiscal cross-validation, and SEFAZ reconciliation.

## Impact
- Backend: `Core.Modules.Invoicing`, `Core.Modules.Shared`, `Core.Modules.Audit`, `Core.API`.
- Frontend: `apps/open_ecommerce_front`.
