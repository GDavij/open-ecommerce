## MODIFIED Requirements

### Requirement: Local infrastructure via Docker Compose
The repository SHALL provide a Docker Compose file that starts PostgreSQL, Azurite and RabbitMQ with pinned image versions, named volumes and health checks, and starts the API only after dependencies are healthy.

#### Scenario: One-command start on a clean machine
- **WHEN** a developer copies `.env.example` to `.env` and runs `docker compose up`
- **THEN** all services start without root-owned host paths and the API becomes reachable

#### Scenario: Dependency readiness
- **WHEN** PostgreSQL or RabbitMQ is not yet healthy
- **THEN** the API container waits instead of crashing
