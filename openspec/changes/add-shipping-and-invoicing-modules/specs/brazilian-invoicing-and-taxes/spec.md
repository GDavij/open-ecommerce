# brazilian-invoicing-and-taxes Specification

## Purpose
Specification of Brazilian fiscal invoicing (Nota Fiscal Eletrônica - NF-e), multi-state tax calculation using the Strategy Pattern (ICMS, DIFAL, PIS, COFINS, IPI), 44-digit access key generation, and simulated SEFAZ authorization for Open Ecommerce.

## Requirements

### Requirement: State Tax Calculation Strategy Pattern
The system SHALL calculate Brazilian sales taxes according to the destination state (UF) using an extensible Strategy Pattern (`IBrazilianStateTaxStrategy`).

#### Scenario: State-specific tax calculation
- **WHEN** tax calculation is requested for an order originating from SP to destination UF (e.g. SP, RJ, MG, PR, RS, or generic UF)
- **THEN** the corresponding state strategy executes:
  - Intra-state (SP -> SP): 18% ICMS standard rate, 1.65% PIS, 7.60% COFINS
  - Inter-state (e.g. SP -> RJ/MG/RS): 12% inter-state ICMS rate + destination DIFAL rate calculation
  - Inter-state (SP -> North/Northeast/Center-West/ES): 7% inter-state ICMS rate + destination DIFAL
- **AND** a detailed `TaxBreakdown` is generated per item and for the order total

### Requirement: Fiscal Invoice Issuance & 44-digit NF-e Key
The system SHALL generate and record a `FiscalInvoice` for eligible paid orders.

#### Scenario: Invoice creation
- **WHEN** `POST /api/invoicing/v1/FiscalInvoices` is called with:
  - `OrderId`: valid identifier of a paid order
  - `CustomerTaxId`: CNPJ or CPF of recipient
  - `Items`: itemized prices and NCM codes
- **THEN** tax calculations are executed via the state strategy
- **AND** a valid 44-digit NF-e Access Key (`ChaveDeAcesso`) is generated conforming to the official SEFAZ schema:
  - `cUF` (2 digits) + `AAMM` (4 digits) + `CNPJ` (14 digits) + `mod` (55) + `serie` (3 digits) + `nNF` (9 digits) + `tpEmis` (1 digit) + `cNF` (8 digits) + `cDV` (1 modulo 11 check digit)
- **AND** the invoice is persisted in status `PendingAuthorization`

### Requirement: Mocked SEFAZ SefazIntegrationService
The system SHALL simulate official SEFAZ (Secretaria da Fazenda) authorization protocols with digital certificate signing and status codes (100 - Autorizado o uso da NF-e).

#### Scenario: SEFAZ transmission & authorization
- **WHEN** `POST /api/invoicing/v1/FiscalInvoices/{id}/transmit` is invoked
- **THEN** the invoice is digitally verified against SEFAZ rules
- **AND** a SEFAZ Protocol Number (`135260000000000`) and authorization timestamp are returned
- **AND** invoice status transitions to `Authorized`
- **AND** `FiscalInvoiceAuthorizedIntegrationEvent` is published

## Data Model & Entities
- `FiscalInvoice`: Aggregate root (Id, OrderId, Series, InvoiceNumber, AccessKey, SefazProtocol, Status, TotalAmount, TotalTaxAmount, DestinationState, CustomerTaxId, IssuedAt, AuthorizedAt).
- `FiscalInvoiceItem`: Itemized line item (Id, FiscalInvoiceId, ProductId, ProductName, Ncm, Quantity, UnitPrice, TotalPrice, IcmsAmount, PisAmount, CofinsAmount).
- `TaxBreakdown`: Value object capturing aggregated tax components (IcmsTotal, PisTotal, CofinsTotal, DifalTotal, EffectiveTaxRate).
