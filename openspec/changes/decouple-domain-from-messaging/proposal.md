## Why
`Collaborator.IsAdmin(IRequestClient<...>)` and `IsDeleted(...)` pass a messaging client into a domain entity, and handlers send three or four request clients each. The domain depends on infrastructure, which hurts testing and blocks replacing the bus cleanly.

## What Changes
- Remove messaging types from domain entities; entities expose pure state/behaviour only.
- Introduce small application-level ports (for example `IAdministratorLookup`, `ICollaboratorStatusLookup`) in HumanResources, implemented by a messaging adapter in Infrastructure.
- Handlers depend on ports instead of request clients.
- Out of scope: changing which module owns the data, adding caching.

## Capabilities
### New Capabilities
- (none)

### Modified Capabilities
- `module-messaging`: removes the documented coupling debt for the domain layer.

## Impact
HumanResources domain (`Collaborator`), its handlers (Create/Update/Delete/Search collaborators, contracts), `IsAuthenticated` decorator. Depends on `replace-masstransit-with-wolverine`.
