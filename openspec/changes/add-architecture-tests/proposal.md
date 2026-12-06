## Why
Module boundaries are a convention today. For a Modular Monolith showcase the rules must be enforced by tests so no module can reference another module's internals or persistence.

## What Changes
- Add an architecture test project using `NetArchTest.Rules`.
- Rules: Stock, UserAccess and HumanResources depend only on `Core.Modules.Shared`; no module references another module's namespaces; domain does not depend on infrastructure or messaging libraries; DbContexts are only used inside their own module.
- Out of scope: refactoring violations found (they become follow-up tasks recorded in the test output).

## Capabilities
### New Capabilities
- `architecture-guardrails`: automated module-boundary enforcement.

### Modified Capabilities
- (none)

## Impact
New test project and CI step. Run after `decouple-domain-from-messaging` so the domain rule can pass.
