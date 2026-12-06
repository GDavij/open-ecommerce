# Open Ecommerce

A Modular Monolith e-commerce and logistics platform built with **.NET 10 LTS** (C# 14), **WolverineFx**, **Entity Framework Core 10** (PostgreSQL), **RabbitMQ**, **Keycloak** (OIDC), and a **Flutter** client application (Web, Linux, and Mobile).

## Architecture Overview

`apis/OpenEcommerceCore` hosts `Core.API` and **10 bounded-context modules** under `apis/OpenEcommerceCore/modules/`:

| Module | Responsibilities |
| :--- | :--- |
| `Core.Modules.UserAccess` | Collaborator and client IAM, OIDC/JWT policy enforcement, session and permission management. |
| `Core.Modules.Stock` | Product catalog, brands, measure units, tags, inventory reservations, and restock demands. |
| `Core.Modules.HumanResources` | Collaborator directory, contracts, roles, and organizational operations. |
| `Core.Modules.Customers` | Customer master data, delivery address books, and interaction history. |
| `Core.Modules.Ordering` | Shopping cart lifecycle, checkout orchestration, and compensating stock release on payment refusal. |
| `Core.Modules.Shipping` | Shipment lifecycle, route waypoints, delivery PIN verification, and courier tracking. |
| `Core.Modules.Invoicing` | Invoice generation and fiscal document workflows. |
| `Core.Modules.Finance` | Departmental budgets, procurement clearances, and accounts payable settlements. |
| `Core.Modules.Audit` | Append-only audit ledger subscribing to cross-module integration events. |
| `Core.Modules.Shared` | Cross-module commands, integration events, shared result types, and domain constants. |

### Key Technical Decisions

- **Bounded Context Isolation:** Modules have zero direct project or `DbContext` references to one another; cross-module communication uses `WolverineFx` commands and integration events over `RabbitMQ`.
- **Architecture Enforcement:** `Core.Architecture.Tests` (`NetArchTest.Rules`) enforces module independence, naming rules, and persistence boundaries automatically.
- **Identity & Auth:** `Core.API` validates OIDC JWT Bearer tokens issued by Keycloak, including native Linux loopback OIDC sign-in in the Flutter desktop client (`apps/open_ecommerce_front`).

## Running Tests

### 1. Offline Unit & Architecture Tests (No External Infrastructure Required)

#### .NET (Architecture + 9 Module Test Suites — 299 tests)

Run all offline `.NET` tests (excluding `Core.Integration.Tests` and `Core.Persistence.IntegrationTests`):

```bash
dotnet test apis/OpenEcommerceCore/OpenEcommerceCore.sln \
  --filter "FullyQualifiedName!~Core.Integration.Tests&FullyQualifiedName!~Core.Persistence.IntegrationTests" \
  --logger "console;verbosity=minimal"
```

#### Flutter (Web / Linux / Mobile Client — 139 tests)

```bash
cd apps/open_ecommerce_front
flutter pub get
flutter analyze --no-fatal-infos
flutter test --coverage
```

### 2. Persistence & Outbox Integration Tests (Testcontainers)

`apis/OpenEcommerceCore/tests/Core.Persistence.IntegrationTests` uses `Testcontainers.PostgreSql` (`postgres:17-alpine`) and `Testcontainers.RabbitMq` (`rabbitmq:4.4-alpine`), pinned by `@sha256` digest, to verify EF Core persistence (`AuditContext`) and Wolverine PostgreSQL outbox + RabbitMQ event delivery:

```bash
dotnet test apis/OpenEcommerceCore/tests/Core.Persistence.IntegrationTests/Core.Persistence.IntegrationTests.csproj -c Release
```

### 3. Isolated Checkout Integration Tests (Full Compose Stack)

`apis/OpenEcommerceCore/tests/Core.Integration.Tests` exercises end-to-end checkout flows against a dedicated isolated environment (PostgreSQL, RabbitMQ, Azurite, Keycloak, and scenario doubles) and requires `OPEN_ECOMMERCE_ISOLATED_CHECKOUT=1`:

```bash
OPEN_ECOMMERCE_ISOLATED_CHECKOUT=1 dotnet test apis/OpenEcommerceCore/tests/Core.Integration.Tests/Core.Integration.Tests.csproj
```

## CI Pipeline

The GitHub Actions workflow (`.github/workflows/ci.yml`) runs with least-privilege `contents: read` permissions:

1. **`api`**: Restores and builds `OpenEcommerceCore.sln` (`-warnaserror`), runs the 299 offline unit and architecture tests with `XPlat Code Coverage`, audits NuGet dependencies (`--vulnerable --include-transitive`), and uploads `api-tests-and-coverage`.
2. **`integration`**: Runs `Core.Persistence.IntegrationTests` with Testcontainers (`postgres:17-alpine` and `rabbitmq:4.4-alpine`) and uploads `integration-tests-and-coverage`.
3. **`flutter`**: Runs `flutter analyze --no-fatal-infos`, `flutter test --coverage` (139 tests), and uploads `flutter-coverage` (`lcov.info`).
4. **`dependency-review`**: Runs `actions/dependency-review-action` on pull requests (`fail-on-severity: high`, gating).

### Scope Decisions (E2E Web & Performance)

- **`e2e-web` (Playwright) excluded from initial CI:** End-to-end browser tests require the full Docker Compose stack (PostgreSQL, RabbitMQ, Azurite, Keycloak realm import, Moto, scenario doubles, `Core.API`, and Flutter web build), which exceeds the lightweight PR gate budget and is deferred to a dedicated compose-backed E2E workflow.
- **Performance scenario decision:** No synthetic microbenchmark is published in CI. The platform's critical paths are transactional modular-monolith workflows (EF Core + Wolverine outbox + RabbitMQ + OIDC), where shared CI runner loopback/IPC variance outweighs any regression signal; meaningful load testing belongs to a dedicated staging environment with the full compose stack.

### Container Image Digests

All `Dockerfile` and Compose images are pinned by tag and `@sha256` digest (`apis/OpenEcommerceCore/Dockerfile`, `apis/OpenEcommerceCore/docker-compose.yml`, and `services/scenario-doubles/compose.yaml`), including `motoserver/moto:5.1.21`.

## Documentation

- [Communication Architecture](docs/core-api/communication-architeture.md)
- [OpenAPI Specification](docs/openapi/openapi.json)
- [Showcase Manual](docs/SHOWCASE_MANUAL.md)
- [Zero-Data Web/Android/GPS Test Plan](docs/zero-data-web-android-gps-test-plan.md)
- [Local Commerce & Delivery Acceptance Guide](docs/local-commerce-delivery-acceptance.md)
- [Android Debug Setup](docs/android-debug-setup.md)
