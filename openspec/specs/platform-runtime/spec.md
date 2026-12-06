# platform-runtime Specification

## Purpose
Specification of the hosting model, runtime configuration, per-module persistence contexts, blob storage, messaging transport configuration, and local container orchestration for the Open Ecommerce platform.

---

## Implemented Requirements (As-Is Codebase)

### Requirement: Modular Monolith Host Pipeline
The system SHALL expose a single unified web host (`Core.API`) that composes and registers every domain module without hard cross-module code coupling.

#### Scenario: Service registration in Program.cs
- **WHEN** the host initializes
- **THEN** it registers:
  - `RegisterSharedModule()`: common services, config provider, memory measures
  - `RegisterUserAccessModule()` + `AddUserAccessControllers()`: UserAccess services, DB context, controllers
  - `RegisterStockModule()` + `AddStockControllers()`: Stock services, DB context, controllers, Azure Blob clients
  - `RegisterHumanResourcesModule()` + `AddHumanResourcesControllers()`: HR services, DB context, controllers
  - `AddMassTransit()`: bus registration with kebab-case endpoints and RabbitMQ transport
  - Swagger/OpenAPI explorer with per-module API group inclusion filters

#### Scenario: Database Migration Execution on Startup
- **WHEN** the host starts in a non-Development environment (`!app.Environment.IsDevelopment()`)
- **THEN** it automatically applies pending EF Core migrations across all three module databases:
  - `app.RunStockMigrations()`
  - `app.RunUserAccessMigrations()`
  - `app.RunHumanResourcesMigrations()`

---

### Requirement: Multi-Database Isolation
Each bounded context SHALL own a dedicated PostgreSQL database with an independent connection string passed via environment variables.

#### Scenario: Module Connection Strings
- **WHEN** module contexts are configured:
  - UserAccess reads `USER_ACCESS_POSTGRES_DATABASE`
  - Stock reads `STOCK_POSTGRES_DATABASE`
  - HumanResources reads `HUMAN_RESOURCES_POSTGRES_DATABASE`
- **THEN** no foreign keys or cross-database joins exist between them

---

### Requirement: Azure Blob Storage and Azurite Integration
The system SHALL store binary media in blob storage using `Azure.Storage.Blobs`.

#### Scenario: Local Emulator Configuration
- **WHEN** running locally
- **THEN** the system connects to Azurite emulator via `BLOB_CLIENT_STORAGE_CONNECTION_STRING` (defaulting to `http://localhost:10000` or the Azurite container)
- **AND** automatically provisions the required containers:
  - `product-images`: stores product catalog photos
  - `job-applications`: stores applicant resume PDFs/DOCXs

---

### Requirement: Current Dependency and Toolchain Baseline
The solution targets .NET 6.0 (`net6.0`) with `global.json` pinned to SDK `6.0.0`, EF Core 6.0.2x, Npgsql 6.0.22, MassTransit 8.1.3, MediatR 12.2.0, and FluentValidation 11.3.0.

---

## Unfinished and Incomplete Features (Gap Catalogue)

### Requirement: Docker Compose Infrastructure Defects
The current `docker-compose.yml` has critical flaws that prevent smooth execution on clean developer environments:

#### Scenario: Privileged Host Path Volume Mounts
- **WHEN** `docker compose up` is executed on Linux
- **THEN** it attempts to mount host paths under `/var/coreapi/postgres`, `/var/coreapi/azurite`, and `/var/coreapi/rabbitmq`
- **AND** fails with permission errors unless the user manually creates these directories with `sudo` and gives broad permissions
- **STATUS:** **UNFINISHED / DEFECT — Must be migrated to named Docker volumes.**

#### Scenario: Missing Dependency Health Checks and Race Conditions
- **WHEN** the containers start up simultaneously
- **THEN** `dev-api` starts immediately while PostgreSQL and RabbitMQ are still initializing
- **AND** the API crashes or fails to connect because `depends_on` lacks `condition: service_healthy`
- **STATUS:** **UNFINISHED / DEFECT — Health checks and conditional dependency ordering missing.**

#### Scenario: Unpinned Container Image Tags
- **WHEN** running the compose environment
- **THEN** `postgres:16`, `azurite` (unpinned latest), and `rabbitmq:3-management` are pulled
- **STATUS:** **UNFINISHED — Needs strict image tag pinning.**

### Requirement: Outdated and Unbuildable Toolchain
The repository cannot be built with standard modern .NET tooling without installing legacy end-of-life .NET 6 SDKs.
- **STATUS:** **UNFINISHED — Target of the `upgrade-dotnet-10-toolchain` change.**
