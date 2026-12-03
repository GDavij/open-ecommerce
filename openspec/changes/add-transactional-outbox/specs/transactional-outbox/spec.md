## ADDED Requirements

### Requirement: Atomic state change and event publication
The system SHALL persist outgoing integration events in the same database transaction as the state change that produced them and deliver them to RabbitMQ after commit.

#### Scenario: Commit publishes the event
- **WHEN** a product is created and the transaction commits
- **THEN** exactly one `ProductCreatedIntegrationEvent` is delivered

#### Scenario: Rollback publishes nothing
- **WHEN** the transaction rolls back after the event was enqueued
- **THEN** no event is delivered

#### Scenario: Broker outage
- **WHEN** RabbitMQ is unavailable at commit time
- **THEN** the event stays in the outbox and is delivered when the broker returns
