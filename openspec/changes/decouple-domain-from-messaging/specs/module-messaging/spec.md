## MODIFIED Requirements

### Requirement: Known coupling debt (as-is)
Domain entities SHALL NOT reference any messaging or bus type. Cross-module lookups SHALL be reached through application ports implemented in the Infrastructure layer.

#### Scenario: Domain has no bus dependency
- **WHEN** the HumanResources domain project references are inspected
- **THEN** no messaging library types appear in domain entities

#### Scenario: Handler uses a port
- **WHEN** a handler needs to know whether a collaborator is an administrator
- **THEN** it calls a port whose implementation performs the cross-module query

#### Scenario: Handler tests without a bus
- **WHEN** a handler is unit tested
- **THEN** the port is substituted and no messaging infrastructure is required
