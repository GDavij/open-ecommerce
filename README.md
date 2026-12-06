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

#### .NET (Architecture + 9 Module Test Suites)

Run all offline `.NET` tests (excluding `Core.Integration.Tests`, which requires PostgreSQL and RabbitMQ):

```bash
dotnet test apis/OpenEcommerceCore/OpenEcommerceCore.sln \
  --filter "FullyQualifiedName!~Core.Integration.Tests" \
  --logger "console;verbosity=minimal"
```

#### Flutter (Web / Linux / Mobile Client)

```bash
cd apps/open_ecommerce_front
flutter test --no-pub
```

### 2. Integration Tests (Requires PostgreSQL & RabbitMQ)

`apis/OpenEcommerceCore/tests/Core.Integration.Tests` exercises real database persistence and messaging transport and requires local Docker/Compose services (PostgreSQL, RabbitMQ, Azurite, Keycloak) to be running:

```bash
dotnet test apis/OpenEcommerceCore/tests/Core.Integration.Tests/Core.Integration.Tests.csproj
```

## Documentation

- [Communication Architecture](docs/core-api/communication-architeture.md)
- [OpenAPI Specification](docs/openapi/openapi.json)
- [Showcase Manual](docs/SHOWCASE_MANUAL.md)
- [Zero-Data Web/Android/GPS Test Plan](docs/zero-data-web-android-gps-test-plan.md)
