## ADDED Requirements

### Requirement: Isolated local acceptance environment

The platform SHALL provide a disposable local Podman environment with unique resource names, new volumes and loopback-only host bindings. It SHALL generate a run-specific identity overlay and runtime configuration without writing credentials into the repository.

#### Scenario: Start with fresh databases

- **WHEN** an operator starts a new acceptance run in a fresh runtime directory
- **THEN** the workflow provisions PostgreSQL, RabbitMQ with MQTT, Azurite, Keycloak and the API on a private pod network
- **AND** it creates Stock and Customers tables only after validating the run marker and confirming that the databases contain no application tables
- **AND** it starts with fixture seeding disabled

#### Scenario: Protect existing data

- **WHEN** either schema destination has a missing or incorrect marker or any existing application or migration table
- **THEN** schema creation fails for that destination
- **AND** the workflow does not adopt, reset or amend migration history in any existing database
