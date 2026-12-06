## Why

The architecture review found module guards that skipped Shipping and Invoicing, authorization policies that were registered but not applied, and checkout events published after the order save.

## What Changes

- Architecture tests cover every concrete module, every module DbContext, and domain independence from that module's infrastructure and from Wolverine.
- Ordering, Finance, Invoicing, Shipping, Customers, and Audit controllers require a registered policy. Checkout requires Administrator or the `orders:checkout` scope. Database seed, reset, and status require `platform:operate`.
- Checkout enrolls the order DbContext in `IDbContextOutbox` and flushes the placed and paid events with that save.
- Integration journeys that need a protected route authenticate with the test staff scheme.

## Capabilities

### Modified Capabilities

- `oidc-resource-server`: policies are enforced on the newer module controllers.
- `transactional-outbox`: checkout integration events join the order save.
- `architecture-tests`: the guard now includes all nine modules.

## Impact

`Core.API/Program.cs`, the six module controller sets, `CheckoutOrderCommandHandler`, and the architecture, ordering, and integration test projects. No remote push. Payment authorization stays the existing simulation flag.
