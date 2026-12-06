## Why

The finance restock button reported success without creating an order. Checkout ignored the name and address typed in the sheet. Invoice settlement called a route the finance module does not expose, and cancellation omitted the customer id the order command requires.

## What Changes

- A showcase restock route finds or creates a supplier, attaches one catalog product, and stores the CNPJ and justification as a demand message when a collaborator exists.
- The finance list reads those restock orders.
- Storefront checkout sends the typed customer and address.
- Invoice settlement calls the pay command with a local reference.
- Order cancellation sends the customer id and surfaces a failure.

## Impact

Host orchestration in `Core.API`. No new cross-module project reference. No remote push. The supplier aggregate still has no CNPJ field.
