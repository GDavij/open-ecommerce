# Capability: AI Fiscal Document Intelligence & Audit Reconciliation

## Requirements

### Requirement: Document Intelligence Extraction Seam
The Invoicing bounded context shall provide an extensible abstraction `IFiscalDocumentIntelligenceService` capable of extracting structured fiscal metadata (access key, issuer/recipient tax IDs, total invoice amount, and ICMS/PIS/COFINS tax figures) from uploaded document images, PDF text, or formatted DANFE payloads.

#### Scenario: Simulated AI Provider extracts structured DANFE fields
- Given a raw DANFE text or base64 document
- When analyzed by `SimulatedFiscalIntelligenceService`
- Then structured values including AccessKey, TotalAmount, and tax breakdowns are extracted with an overall confidence score between 0.0 and 1.0.

### Requirement: Mathematical Discrepancy & Anti-Fraud Verification
The system shall cross-validate extracted document figures against the issued SEFAZ fiscal invoice record.

#### Scenario: Complete Match
- Given an extracted document with values matching the issued `FiscalInvoice` within 0.02 tolerance and a valid 44-digit access key
- When audited
- Then the status is `VerifiedMatch`, `IsReconciled` is true, and confidence is $\ge 0.95$.

#### Scenario: Discrepancy Flagged
- Given an extracted document where total amount or tax withholding differs from the invoice by more than 0.05
- When audited
- Then the status is `DiscrepancyDetected`, `IsReconciled` is false, and specific discrepancy notes are recorded.

#### Scenario: Suspected Fraud or Invalid Key
- Given an extracted document with an invalid 44-digit access key failing Modulo 11 checksum or mismatching the target invoice
- When audited
- Then the status is `SuspectedFraudOrInvalidKey`, `IsReconciled` is false, and an urgent security note is appended.

### Requirement: Immutable Audit Trail
Each fiscal document audit shall publish an integration event `FiscalDocumentAuditedIntegrationEvent` via Wolverine outbox to record the audit in the compliance ledger (`Core.Modules.Audit`).
