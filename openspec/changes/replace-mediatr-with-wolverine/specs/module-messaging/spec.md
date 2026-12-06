## MODIFIED Requirements

### Requirement: HTTP use cases are dispatched through a mediator
Every HTTP use case SHALL be a command or query with a dedicated handler, dispatched from controllers through Wolverine `IMessageBus`, with FluentValidation validators executed before the handler for each command or query.

#### Scenario: Controller forwards a command
- **WHEN** a controller action receives a request
- **THEN** it invokes the command or query through Wolverine and exactly one handler in the owning module handles it

#### Scenario: Invalid command rejected
- **WHEN** a command fails its FluentValidation validator
- **THEN** the handler is not executed and the same validation error response as before is returned
