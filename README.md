# Open E-commerce

A Modular Monolith e-commerce backend built with C# and .NET, structured around isolated bounded contexts, CQRS, and asynchronous inter-module messaging.

## Problem & Objective

The project models an e-commerce administrative and core domain without premature microservice deployment overhead, while keeping module boundaries explicit so individual contexts can evolve or be extracted independently:

- **Explicit module boundaries:** Each module owns its domain entities, use cases, database context, and HTTP controllers.
- **Decoupled cross-module communication:** Modules communicate through shared integration contracts and asynchronous messaging rather than direct database or internal service coupling.
- **Testability without infrastructure:** Application command/query handlers and validators are covered by unit tests using mocked `DbContext` and `MassTransit` abstractions.

## Architecture & Technical Decisions

The solution lives under [`apis/OpenEcommerceCore`](apis/OpenEcommerceCore/OpenEcommerceCore.sln) and is composed of:

- **`Core.API`** — ASP.NET Core host that wires module DI registrations, controllers, Swagger/OpenAPI, EF Core migrations, and MassTransit/RabbitMQ configuration.
- **`Core.Modules.UserAccess`** — Authentication, JWT/HMAC-SHA512 token issuance and validation, password derivation, client/collaborator sessions, and sector-based authorization consumers.
- **`Core.Modules.Stock`** — Products, brands, measure units, product tags, product images (Azure Blob Storage), and restock demands.
- **`Core.Modules.HumanResources`** — Collaborator management and domain events published to downstream modules.
- **`Core.Modules.Shared`** — Cross-module integration events, messaging contracts, shared enums, and configuration abstractions.

### Key Patterns & Stack

- **Runtime & Web:** C# / .NET (`net6.0` target framework with `latestMajor` SDK roll-forward in [`global.json`](apis/OpenEcommerceCore/global.json)), ASP.NET Core, Swashbuckle (Swagger).
- **CQRS & Validation:** `MediatR` for in-process command/query dispatch; `FluentValidation` for request validation.
- **Asynchronous Messaging:** `MassTransit` with `RabbitMQ` for integration events (e.g., `CreatedCollaboratorIntegrationEvent`) and cross-module request/response authentication checks.
- **Persistence & Storage:** PostgreSQL (separate database per module via Entity Framework Core + Npgsql) and Azure Blob Storage (`Azure.Storage.Blobs`, backed by Azurite locally).
- **Testing:** `xUnit`, `NSubstitute`, `FluentAssertions`, and `MockQueryable.NSubstitute`.

## Running & Testing Locally

### 1. Unit Tests (No External Infrastructure Required)

The unit test suites (`Core.Modules.Stock.Tests` and `Core.Modules.UserAccess.Tests`) mock database contexts and message bus endpoints, so they run without Docker, PostgreSQL, or RabbitMQ:

```bash
cd apis/OpenEcommerceCore
DOTNET_ROLL_FORWARD=Major dotnet build OpenEcommerceCore.sln
DOTNET_ROLL_FORWARD=Major dotnet test OpenEcommerceCore.sln --no-build
```

> **Note:** `DOTNET_ROLL_FORWARD=Major` allows executing the `net6.0` test assemblies on machines that only have a newer .NET runtime (such as .NET 8/10) installed.

### 2. Local Infrastructure & API Execution (Requires Docker)

To run `Core.API` against PostgreSQL, RabbitMQ, and Azurite:

1. Copy the example environment file and adjust values as needed:
   ```bash
   cd apis/OpenEcommerceCore
   cp .env.example .env
   ```
2. Start the dependencies (or full stack) via Docker Compose:
   ```bash
   docker compose up -d
   ```
3. Run the API locally (if running outside the `dev-api` container, ensure the connection strings in `.env` point to `localhost` / `127.0.0.1` and ports `5432`, `5672`, `10000`):
   ```bash
   dotnet run --project Core.API/Core.API.csproj
   ```

## Documentation Index

- [Communication Architecture](docs/core-api/communication-architeture.md)
- **User Access Module:** [Definition](docs/core-api/modules/user-access/user-access-definition.md) · [Domain Entities](docs/core-api/modules/user-access/user-access-domain-entities.md) · [Use Cases](docs/core-api/modules/user-access/user-access-use-cases.md)
- **Stock Module:** [Definition](docs/core-api/modules/stock/stock-definition.md) · [Domain Entities](docs/core-api/modules/stock/stock-domain-entities.md) · [Use Cases](docs/core-api/modules/stock/stock-use-cases.md)
- **Human Resources Module:** [Definition](docs/core-api/modules/human-resources/human-resources-definition.md) · [Domain Entities](docs/core-api/modules/human-resources/human-resources-domain-entities.md) · [Use Cases](docs/core-api/modules/human-resources/human-resouces-use-cases.md)
