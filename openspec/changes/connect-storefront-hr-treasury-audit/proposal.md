## Why

The B2C checkout, HR screen, treasury, tax guides, and audit ledger were visible in the app without using the modules that already own that work.

## What Changes

- Storefront checkout adds the cart, runs the existing Ordering checkout, issues an NF-e, and ensures a Shipping shipment.
- Showcase reads for staff, contracts, applications, and couriers come from the owning modules.
- Finance exposes a treasury projection and a persisted tax-guide ledger.
- The app gains an audit-ledger screen.

## Capabilities

### Modified Capabilities

- `order-checkout`: the storefront path now persists the order.
- `brazilian-invoicing-and-taxes`: a paid storefront order issues an NF-e.
- `shipping-and-tracking`: a paid storefront order has a shipment.
- `finance-budget`: treasury and tax-guide reads are part of the finance ledger.
- `audit-trail`: the ledger is reachable from the app.

## Impact

Host orchestration in `Core.API`. No new cross-module project reference. No remote push.
