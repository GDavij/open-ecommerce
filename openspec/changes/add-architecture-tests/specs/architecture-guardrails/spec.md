## ADDED Requirements

### Requirement: Module boundaries are enforced by tests
The build SHALL fail when a module references another module's namespaces or DbContext, or when domain types depend on infrastructure or messaging libraries.

#### Scenario: Cross-module reference
- **WHEN** Stock code references a HumanResources type
- **THEN** the architecture test fails with the offending type listed

#### Scenario: Domain purity
- **WHEN** a domain entity references a messaging type
- **THEN** the architecture test fails

#### Scenario: Allowed dependency
- **WHEN** a module references `Core.Modules.Shared`
- **THEN** the architecture test passes
