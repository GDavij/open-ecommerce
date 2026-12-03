## Why
Handlers save to PostgreSQL and then publish an event. A crash between the two loses the event and leaves modules inconsistent (the Stock docs already call out eventual consistency and retries). A transactional outbox removes the dual write and is a core showcase pattern.

## What Changes
- Enable Wolverine's EF Core transactional outbox for the Stock, UserAccess and HumanResources contexts.
- Publish integration events inside the same transaction as the state change.
- Add outbox tables through EF migrations per module.
- Add a test that proves no event is lost when the transaction rolls back and none is duplicated on commit.
- Out of scope: idempotent consumers beyond Wolverine defaults, event versioning.

## Capabilities
### New Capabilities
- `transactional-outbox`: guarantees atomic state change and event publication.

### Modified Capabilities
- `module-messaging`: remove the dual-write risk.

## Impact
Each module DbContext and migrations, handlers that publish events, `Program.cs` Wolverine configuration. Depends on `replace-masstransit-with-wolverine` and `upgrade-dotnet-10-toolchain`.
