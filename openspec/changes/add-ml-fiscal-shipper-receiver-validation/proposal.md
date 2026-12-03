# Change: Add ML Fiscal Shipper-Receiver Validation & Simulation Engine

## Why
In enterprise logistics, supply chains, and multi-state B2B/B2C fulfillment in Brazil, discrepancies between data provided by the **Shipper** (Embarcador/Remetente: declared weight, NCM code, CFOP, origin address) and the **Receiver** (Destinatário: corporate/personal tax ID, destination state, receiving dock requirements) cause severe logistics delays, SEFAZ rejections, interstate DIFAL tax fines, and cargo detention at state borders.

By introducing an **ML Fiscal Shipper-Receiver Validation & Simulation Engine**, Open Ecommerce enables:
1. Intelligent cross-validation of Shipper and Receiver declarations before official invoice submission.
2. Machine learning / heuristic consistency scoring ($0.0$ to $1.0$) evaluating NCM taxonomy fit, interstate CFOP alignment, address-to-UF jurisdiction validity, and physical-fiscal ratios.
3. Realistic end-to-end NF-e simulation generating authentic 44-digit Modulo 11 access keys, SEFAZ authorization protocol numbers, and exact Brazilian tax breakdowns (ICMS, DIFAL, FECP, PIS, COFINS).
4. Wolverine Transactional Outbox publishing to `Core.Modules.Audit` for immutable compliance verification.
5. Interactive Flutter UI cockpit allowing logistics operators to simulate NF-e issuance, visualize ML consistency gauges, and inspect interstate tax routes.

## What Changes
- Add domain models & contracts in `Core.Modules.Invoicing`:
  - `ShipperDeclaration`, `ReceiverDeclaration`, `DeclaredFiscalItem`
  - `MlFiscalValidationResult`, `SimulatedFiscalInvoiceResponse`
  - `IMlFiscalValidationService` and `MlFiscalValidationService`
- Add entity `ShipperReceiverFiscalValidation` in `Core.Modules.Invoicing.Domain.Entities`.
- Add CQRS commands:
  - `SimulateFiscalInvoiceGenerationCommand`
  - `ValidateShipperReceiverCommand`
- Expose RESTful endpoints in `FiscalInvoicesController`.
- Define `ShipperReceiverFiscalValidatedIntegrationEvent` in `Core.Modules.Shared` and handle in `Core.Modules.Audit`.
- Add Flutter models and UI component `SimulateFiscalDialog` in `apps/open_ecommerce_front`.
- Implement unit, architecture, and integration tests across backend and frontend.

## Capabilities
### New Capabilities
- `ml-fiscal-shipper-receiver-validation`: Intelligent validation of shipper vs receiver cargo declarations, ML consistency scoring, and simulated NF-e issuance.

## Impact
- Backend: `Core.Modules.Invoicing`, `Core.Modules.Shared`, `Core.Modules.Audit`, `Core.API`.
- Frontend: `apps/open_ecommerce_front`.
