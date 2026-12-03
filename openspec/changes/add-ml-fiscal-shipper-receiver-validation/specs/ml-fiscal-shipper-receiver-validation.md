# Capability: ML Fiscal Shipper-Receiver Validation & Simulation

## Requirements

### Requirement: Shipper and Receiver Cross-Validation
The Invoicing bounded context shall provide an intelligent validation service `IMlFiscalValidationService` that cross-validates declarations from the Shipper (origin state, tax ID, declared items, NCM codes, weights) and Receiver (destination state, tax ID, receiving profile).

#### Scenario: Consistent Interstate Declaration
- Given a valid shipper declaration in SP and receiver declaration in RJ with valid NCM codes
- When validated
- Then consistency score is $\ge 0.90$, risk level is `LowRisk`, and interstate tax rules are correctly flagged.

#### Scenario: Jurisdiction or Tax ID Anomaly
- Given a declared interstate transaction with mismatched postal CEP jurisdiction or corrupt tax ID
- When validated
- Then specific discrepancy flags are returned, consistency score is reduced, and risk level is `HighDiscrepancyRisk` or `ModerateReviewRecommended`.

### Requirement: Simulated NF-e Generation
The system shall generate a high-fidelity simulated NF-e including 44-digit Modulo 11 access key, SEFAZ protocol, tax breakdown, and consistency report without committing a state-authorizing SEFAZ lock.
