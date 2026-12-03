## MODIFIED Requirements

### Requirement: Integration events are published after state changes
Modules SHALL publish integration events through Wolverine `IMessageBus` after successful create, update or delete operations. Event and DTO contracts SHALL live in `Core.Modules.Shared/Messaging` and SHALL NOT change shape.

#### Scenario: Product created
- **WHEN** Stock creates a product
- **THEN** `ProductCreatedIntegrationEvent` is published through Wolverine

### Requirement: Cross-module reads use request/response messaging
A module needing data owned by another module SHALL use Wolverine `IMessageBus.InvokeAsync<TResponse>` instead of referencing the other module's persistence.

#### Scenario: HumanResources checks administrator status
- **WHEN** HumanResources must know if a collaborator is an administrator
- **THEN** it invokes `GetCollaboratorIsAdminQuery` and a UserAccess Wolverine handler answers

### Requirement: Transport is RabbitMQ with kebab-case endpoints
The host SHALL configure Wolverine with the RabbitMQ transport using `RABBITMQ_CORE_CONNECTION_STR`, explicit module handler assemblies and a documented, deterministic queue naming convention.

#### Scenario: Handlers registered
- **WHEN** the host starts
- **THEN** UserAccess, Stock and HumanResources handler assemblies are discovered and RabbitMQ queues are declared
