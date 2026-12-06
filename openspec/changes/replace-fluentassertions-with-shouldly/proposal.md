## Why
FluentAssertions v8+ requires a paid licence for commercial use. The repo uses 6.12.0 (Apache 2.0), which is free but no longer maintained in the 6.x line. Moving to a permissively licensed assertion library removes the licence risk before anyone upgrades by accident.

## What Changes
- Replace FluentAssertions in `Core.Modules.Stock.Tests` and `Core.Modules.UserAccess.Tests` with Shouldly (MIT).
- Keep test intent and names unchanged.
- Out of scope: new tests, mocking library changes (NSubstitute stays).

## Capabilities
### New Capabilities
- (none)

### Modified Capabilities
- `stock-catalog`: test tooling requirement.

## Impact
Two test projects. Independent from the other changes; can run right after `upgrade-dotnet-10-toolchain`.
