## MODIFIED Requirements

### Requirement: Test coverage as-is
Handler tests SHALL use xUnit, NSubstitute, Shouldly and MockQueryable, and SHALL NOT depend on any library with a commercial licence requirement.

#### Scenario: No paid assertion library
- **WHEN** test project dependencies are listed
- **THEN** FluentAssertions is absent and Shouldly is present

#### Scenario: Behaviour preserved
- **WHEN** the converted tests run
- **THEN** the same set of tests passes as before the conversion
