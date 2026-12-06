# Logistics Custody & Fiscal Document Intake: Architecture & Industry Pattern

## 1. The Industry Problem: Why 3PLs Verify Rather Than Issue

In Brazilian e-commerce logistics (e.g. Mercado Livre Fulfillment, Loggi, Total Express), a strict legal boundary exists between the **Commercial Seller (Shipper)** and the **Logistics Operator (Carrier/3PL)**:

```
[ Merchant / Seller ERP ] 
        | (Issues commercial NF-e Model 55 via Seller Certificate)
        v
[ Physical Goods + DANFE Paper / Barcode ]
        |
        v  (Physical Drop-off at Cross-docking Hub)
[ Logistics Platform Intake Gate ] 
        ├── Barcode / OCR Scan (AWS Textract)
        ├── SEFAZ Modulo 11 Check Digit Validation
        ├── CNPJ / CPF Mathematical Verification
        ├── Tax Balance Arithmetic (ICMS + PIS + COFINS == Total)
        └── Decision:
              ├── PASSED -> Status: Verified -> Dispatch Unlocked
              └── FAILED -> Status: FiscalHold -> Dispatch Blocked
```

### Why We Never Transmit Simulated Merchant Invoices to Live SEFAZ
Under Brazilian Law 8.137/1990 (Crimes Against the Tax Order), transmitting unauthorized commercial invoices for fictitious transactions ("nota fria") is a federal offense. 

A high-integrity logistics platform does not act as the commercial issuer for third-party sellers. Instead, it enforces an **Intake Verification Gate**:
1. It validates the authenticity of the seller's NF-e using deterministic SEFAZ algorithms and OCR before taking custody.
2. It prevents illegal or fiscally irregular parcels from entering transit, shielding the carrier from tax seizure (apreensão de carga em barreiras fiscais estaduais).

---

## 2. End-to-End Sequence Diagram

```mermaid
sequenceDiagram
    autonumber
    actor Shipper as Merchant / Shipper
    actor Warehouse as Hub Operator
    participant App as Flutter Driver Cockpit
    participant ShipCtrl as ShipmentsController
    participant Bus as Wolverine In-Process Bus
    participant ShipHandler as ShippingHandler
    participant Invoicing as FiscalAuditHandler
    participant Textract as AWS Textract OCR
    participant Domain as FiscalDomainService
    participant Audit as Audit Module (Ledger)

    Shipper->>Warehouse: Delivers package + DANFE document
    Warehouse->>App: Scans DANFE barcode / camera photo
    App->>ShipCtrl: POST /api/shipping/v1/Shipments/{id}/fiscal-intake
    ShipCtrl->>Bus: InvokeAsync(VerifyShipmentFiscalIntakeCommand)
    Bus->>ShipHandler: Handle(VerifyShipmentFiscalIntakeCommand)
    
    rect rgb(240, 248, 255)
        Note over ShipHandler,Invoicing: Cross-Module Wolverine Boundary (No Direct Module Ref)
        ShipHandler->>Bus: InvokeAsync(AnalyzeFiscalDocumentIntegrationCommand)
        Bus->>Invoicing: Handle(AnalyzeFiscalDocumentIntegrationCommand)
        Invoicing->>Textract: ExtractExpense / SchemaParser(Danfe)
        Textract-->>Invoicing: ExtractedFiscalDocument (Keys, CNPJ, Taxes)
        Invoicing->>Domain: ValidateDocument(extracted)
        Domain->>Domain: 1. SEFAZ Modulo 11 check digit<br/>2. Receita Federal CNPJ check<br/>3. ICMS + PIS + COFINS harmony
        Domain-->>Invoicing: FiscalValidationResult (IsValid, Status, Notes)
        Invoicing-->>ShipHandler: AnalyzeFiscalDocumentIntegrationResponse
    end

    alt Document Validated (Valid Checksum & Tax Balance)
        ShipHandler->>ShipHandler: shipment.ApproveFiscalIntake(key, notes)
        ShipHandler->>Bus: PublishAsync(ShipmentFiscalIntakeApprovedIntegrationEvent)
        Bus->>Audit: Consume(ShipmentFiscalIntakeApproved)
        ShipHandler-->>ShipCtrl: FiscalIntakeResponse (Status: Verified, IsApproved: true)
        ShipCtrl-->>App: 200 OK (Dispatch Unlocked)
    else Validation Failed (Corrupted Key or Tax Discrepancy)
        ShipHandler->>ShipHandler: shipment.RejectFiscalIntake(reason)
        ShipHandler-->>ShipCtrl: FiscalIntakeResponse (Status: FiscalHold, IsApproved: false)
        ShipCtrl-->>App: 200 OK (Dispatch Blocked under FiscalHold)
    end
```

---

## 3. Core Technical Invariants & Guardrails

- **Zero Direct Module Dependency:** `Core.Modules.Shipping` does not reference `Core.Modules.Invoicing`. Communication occurs via `Core.Modules.Shared` contracts over WolverineFx.
- **Dispatch Aggregate Gate:** Calling `shipment.Dispatch()` while `FiscalIntakeStatus == FiscalHold` throws `InvalidOperationException("Cannot dispatch shipment while under FiscalHold.")`.
- **Pure Domain Verification:** Modulo 11 and Brazilian Tax ID algorithms execute deterministically in memory with zero external I/O dependency.
- **Audited State Transitions:** Every approved fiscal custody intake is recorded in PostgreSQL through the transactional outbox pattern.
