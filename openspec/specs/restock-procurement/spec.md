# restock-procurement Specification

## Purpose
Specification of inventory procurement, restock orders, demand notifications, and purchase authorization workflows (`Core.Modules.Stock`).

## Requirements

### Requirement: Restock Workflow (Completely Unimplemented / Delayed)
The documented procurement restock process is **0% implemented** in the C# codebase.

#### Scenario: Procurement lifecycle
- **WHEN** product inventory drops below restock thresholds
- **THEN** the following features documented in `docs/core-api/modules/stock/stock-use-cases.md` DO NOT EXIST in code:
  - `Create Restock Order` — **STATUS: DELAYED (No handlers/endpoints)**
  - `Delete Restock Order` — **STATUS: DELAYED (No handlers/endpoints)**
  - `Send Demand Message for Restock Order` — **STATUS: DELAYED (No handlers/endpoints)**
  - `Delete Demand Message from Restock Order` — **STATUS: DELAYED (No handlers/endpoints)**
  - `Denied Restock Order (Finance)` — **STATUS: DELAYED (No handlers/endpoints)**
  - `Resolved Restock Order (Finance)` — **STATUS: DELAYED (No handlers/endpoints)**

## Known Gaps and Incomplete Work
- **Gap 1: Missing Procurement Module:** No handlers, domain entities, database tables, or messaging consumers exist for restock orders.
- **Gap 2: Missing Reorder Level Configuration:** The `Product` entity has `StockUnitCount`, but lacks a `MinimumReorderLevel` or automated threshold alerting mechanism.
