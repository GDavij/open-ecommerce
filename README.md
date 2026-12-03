# Open Ecommerce — Enterprise Modular Monolith Reference Platform

[![.NET 10 LTS](https://img.shields.io/badge/.NET-10.0%20LTS-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](https://opensource.org/licenses/MIT)
[![Feature Showcase: Full Manual & E2E](https://img.shields.io/badge/Showcase-Visual%20Manual%20%26%20E2E-8A2BE2)](docs/SHOWCASE_MANUAL.md)
[![Architecture: Modular Monolith](https://img.shields.io/badge/Architecture-Modular%20Monolith-blue)](docs/core-api/communication-architeture.md)
[![Messaging: WolverineFx](https://img.shields.io/badge/Messaging-WolverineFx-orange)](https://wolverine.netlify.app/)
[![Tests: 305 Passing](https://img.shields.io/badge/Tests-305%20Passing%20(100%25)-success)](docs/QA_TEST_REPORT.md)
[![OpenAPI: v3](https://img.shields.io/badge/OpenAPI-v3%20(53%20Endpoints)-green)](docs/openapi/openapi.json)
[![API Client: Bruno](https://img.shields.io/badge/Client-Bruno%20Ready-7F52FF)](bruno/README.md)

Open Ecommerce is a production-grade **Modular Monolith** reference implementation built with **.NET 10 LTS**, **C# 14**, **Domain-Driven Design (DDD)**, and **Command Query Responsibility Segregation (CQRS)**. It powers an enterprise-grade back-office ERP, CRM, PIM (Product Information Management), and Headless E-Commerce engine with asynchronous event choreography, transactional outbox resilience, and RFC 6749 / RFC 7519 OpenID Connect (OIDC) Resource Server security.

---

## 🎨 Feature Showcase & Visual Manual

A complete end-to-end visual manual featuring 29 high-resolution desktop retina captures, dual-theme support (Obsidian Dark & Clean Minimalist White), 3D spatial logistics digital twin, interactive real street cartography (CartoDB Dark Matter & Positron with live route simulation), Wolverine checkout saga stepper, finance & treasury management hub, human resources operational directory and payroll ledger, deep RBAC role switching, autonomous Node/Bun digital twin carrier simulator, and live multimodal Qwen 2.5-VL OCR invoice extraction is documented in:

👉 **[Complete Feature Showcase & Visual Manual](docs/SHOWCASE_MANUAL.md)**

For the clean-room acceptance run with empty business data, Web/Android coverage, screenshot evidence and real GPS rules, follow the [zero-data Web/Android/GPS test plan](docs/zero-data-web-android-gps-test-plan.md). The showcase captures below are not evidence for that run.

### Visual Highlights
- **Dual-Theme Flutter Shell:** Seamless dynamic switching between Dark Palid Obsidian and Crisp SaaS White themes with persistent state.
- **3D Spatial Logistics Digital Twin:** Real-time 3D isometric spatial projection with interactive Pitch ($15^\circ-75^\circ$) and Yaw ($0^\circ-360^\circ$) orbit controls, São Paulo financial district landmark meshes (MASP, FIESP, Faria Lima, Berrini, CD-01 Hub), elevated neon delivery conduits, 3D van with dynamic headlights, +120m aerial cargo drone flight corridor, and holographic waypoint light beams.
- **Autonomous Digital Twin Simulator Microservice (`port 5050`):** Decoupled Node.js / Bun carrier telemetry and stock replenishment engine that autonomously generates realistic GPS ticks and inventory procurement cycles, with an instant master toggle (`ENABLED` vs `DISABLED (STANDBY)`). When disabled, the platform operates normally with zero side-effects.
- **Interactive Real Street Cartography & Route Simulator:** Dynamic OpenStreetMap / CartoDB vector map switching between Dark Matter and Positron, featuring real São Paulo commercial routes, live route animation controls, dynamic stop dispatch (`+ Dynamic Stop`), arterial traffic flow corridors, and waypoint stop inspection with direct handover.
- **Orders & Wolverine Checkout Saga:** Multi-facet search, VIP Buyer segmentation ($10k+ volume), itemized SKU breakdown, and interactive visual stepper for WolverineFx 5-stage checkout saga with compensating rollback controls.
- **Finance & Treasury Control Hub:** Back-office procurement clearances for restock orders, departmental budget allocations with visual utilization progress bars, accounts payable invoice settlements, 30-day cash flow & 64-day runway projections, and Brazilian GNRE / DARF tax guide settlement.
- **Human Resources & People Operations (RH):** Collaborators directory (CLT vs PJ), Brazilian labor payroll ledger with statutory INSS/IRRF deductions and settlement triggers, fleet driver rosters with CNH compliance, and a 5-stage candidate talent pipeline.
- **Deep Role-Based Access Control (RBAC):** Interactive profile switcher (Super Admin, HR Director, Finance Manager, Logistics Lead, Courier Driver, Warehouse Manager) dynamically gating cancellations, approvals, payroll, and dispatch actions.
- **Multimodal AI OCR:** Native Linux ImageMagick image optimization combined with LM Studio Qwen 2.5-VL for Brazilian SEFAZ NF-e & Danfe extraction.
- **Fleet Logistics & Cockpit:** Real-time shipment status, live radar telemetry, courier PIN verification, and driver dispatch modals.
- **Fiscal Tax Matrix:** Real-time ICMS, PIS, and COFINS rule management across Brazilian federation units.

---

## 🏛️ Architecture Overview

```text
                                  +-----------------------------+
                                  |   OIDC STS (Keycloak/CivID) |
                                  +-----------------------------+
                                                 | (JWT Bearer / JWKS)
                                                 v
+---------------------------------------------------------------------------------------------------+
|                                       Core.API (Host)                                             |
|              [Authorize(Policy = "...")]  |  Swashbuckle OpenAPI v3 (53 Endpoints)                |
+---------------------------------------------------------------------------------------------------+
                                                 |
         +---------------------------------------+---------------------------------------+
         |                                       |                                       |
         v                                       v                                       v
+------------------+                    +------------------+                    +------------------+
|   UserAccess     |                    |      Stock       |                    | HumanResources   |
| (IAM / Auth /    |                    | (Catalog / PIM / |                    | (Staff / HR /    |
|  Clients / Admin)|                    |  Inventory / PO) |                    |  Contracts / Ops)|
+------------------+                    +------------------+                    +------------------+
         |                                       |                                       |
         +-------------------+-------------------+-------------------+-------------------+
                             |                   |                   |
                             v                   v                   v
                    +------------------+  +------------------+  +------------------+
                    |    Customers     |  |     Ordering     |  |     Finance      |
                    | (CRM Master /    |  | (Cart / Checkout |  | (Budgets / PO    |
                    |  VIP / Timeline) |  |  Saga / Orders)  |  |  Auth / Invoices)|
                    +------------------+  +------------------+  +------------------+
                             |                   |                   |
                             +-------------------+-------------------+
                                                 |
                                                 v
                                        +------------------+
                                        |      Audit       |
                                        | (Immutable Event |
                                        |  Ledger / Query) |
                                        +------------------+

       ============================== SHARED INFRASTRUCTURE ==============================
       * WolverineFx: In-Process Mediator & Cross-Module Messaging
       * Transactional Outbox: EF Core 10 + PostgreSQL 17 (Atomic state & event commits)
       * Transport Broker: RabbitMQ 4 (Asynchronous event-driven integration)
```

### Key Architectural Principles
1. **Autonomous Bounded Contexts:** Zero direct project or database references between concrete business modules. Cross-module data sharing is achieved exclusively via commands (`_bus.InvokeAsync<T>`) or integration events (`_bus.PublishAsync(evt)`).
2. **Transactional Outbox (`OE-DATA-001`):** Eliminates dual-write hazards. Entity state mutations and integration events are committed within the same database transaction; Wolverine's background worker dispatches events reliably with at-least-once semantics.
3. **Strict Ubiquitous Naming (`OE-DOMAIN-001`):** Absolute prohibition of `Dto` or `DTO` suffixes across all assemblies. Every entity, record, and payload uses rich, intent-revealing business terms (`ProductSummary`, `RestockOrderResponse`, `AddCartItemCommand`).
4. **RFC 6749 / RFC 7519 OIDC Resource Server (`OE-SEC-001`):** Replaces legacy custom symmetric authentication with standard JWT Bearer validation against external OpenID Connect identity providers (Keycloak / OpenCivID) with fine-grained scope/role policies.
5. **Compensating Checkout Saga (`OE-ARCH-002`):** Multi-module transaction choreography between Ordering and Stock. Inventory reservations are decremented on successful payment or automatically released if authorization fails.

---

## 📦 Modular Bounded Contexts

| Bounded Context | Responsibilities | Key Capabilities |
| :--- | :--- | :--- |
| **`Core.Modules.UserAccess`** | Collaborator & Client IAM | Session management, password hashing, self-service client registration, permissions discovery. |
| **`Core.Modules.Stock`** | Catalog, PIM & Inventory | Brands, measure units, tags, product catalog, supplier master, inventory reservations, restock procurement orders. |
| **`Core.Modules.HumanResources`** | Staff & Organizational CRM | Collaborator profiles, employment contracts, work-hour allocations, job applications, geographic state catalogs. |
| **`Core.Modules.Customers`** | Customer CRM & Master Data | Customer master, delivery address books, staff CRM interaction timeline, lifetime spending VIP upgrades ($10k threshold). |
| **`Core.Modules.Ordering`** | Commerce & Fulfillment | Shopping cart lifecycle, checkout orchestration saga with stock compensation, order fulfillment tracking. |
| **`Core.Modules.Finance`** | Back-Office Procurement | Departmental budget allocations, procurement restock clearance authorizations, vendor invoice settlements. |
| **`Core.Modules.Audit`** | Compliance & Observability | Centralized append-only immutable audit ledger subscribing to cross-module integration events. |

---

## 🛠️ Technology Stack

- **Runtime & Framework:** .NET 10 LTS (`10.0.114`), C# 14, ASP.NET Core 10
- **Mediator & Messaging:** [WolverineFx 6.61](https://wolverine.netlify.app/) (In-process mediator, RabbitMQ transport, and PostgreSQL transactional outbox)
- **Data Persistence:** [Entity Framework Core 10](https://learn.microsoft.com/ef/core/) with [Npgsql PostgreSQL](https://www.npgsql.org/)
- **Validation:** [FluentValidation 11.11](https://docs.fluentvalidation.net/)
- **Security & IAM:** `Microsoft.AspNetCore.Authentication.JwtBearer` with Keycloak 26 / OpenCivID OIDC STS
- **Testing & Quality:** [Shouldly 4.2](https://docs.shouldly.org/) (MIT), [NetArchTest.Rules 1.3](https://github.com/BenMorris/NetArchTest), [NSubstitute 5.3](https://nsubstitute.github.io/), [MockQueryable 7.0](https://github.com/romantitov/MockQueryable), xUnit 2.9
- **API Tooling:** Swashbuckle OpenAPI v3, [Bruno API Client](https://usebruno.com/)

---

## 🧪 Testing & Quality Guardrails

The test commands below start from the repository root. The [QA report](docs/QA_TEST_REPORT.md) records an earlier validation run.

```bash
# Run complete .NET test suite
dotnet test apis/OpenEcommerceCore/OpenEcommerceCore.sln --logger "console;verbosity=minimal"

# Run complete Flutter test suite
(cd apps/open_ecommerce_front && flutter test)
```

---

## Verify checkout compensation

When payment is declined after two cart lines reserve stock, the Ordering handler requests a release for each reservation, retains the cart, and leaves the order unsaved. Run the focused unit test with the .NET 10 SDK:

```bash
dotnet test apis/OpenEcommerceCore/tests/Core.Modules.Ordering.Tests/Core.Modules.Ordering.Tests.csproj \
  --filter 'FullyQualifiedName~Checkout_ShouldCompensateAndReleaseReservations_WhenPaymentFails'
```

The test substitutes the persistence context and message bus and uses a deterministic local payment authorizer. It targets the commands sent to Stock and the absence of saved orders and order events. The current test stops during persistence substitute setup. Confirm that the reservations are released with an integration run.

---

## Run the API locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/) and use a [Compose-compatible container runtime](https://docs.docker.com/compose/). From the repository root, start PostgreSQL, RabbitMQ, Azurite, and Keycloak, then run the API with its Development launch profile:

```bash
cd apis/OpenEcommerceCore
docker compose up -d dev-postgres-db rabbit-mq azurite-emulator keycloak
dotnet run --project Core.API/Core.API.csproj --launch-profile Core.API
```

Open [Swagger UI on port 5055](http://localhost:5055/swagger) or check [API health](http://localhost:5055/healthz). If you start the Compose `dev-api` service instead, its configured Swagger address is [port 8080](http://localhost:8080/swagger).

---

## Workspace Profiles

The local preview has thirteen dedicated workspace profiles. Administrator opens Administration only; customer shopping, courier work and each staff area use separate issuer-backed roles. Business API policies enforce the same boundaries as navigation.

See [workspace profiles and local demo setup](docs/security/workspace-profiles.md) for the complete matrix, local identity provisioning and the explicit `OPEN_ECOMMERCE_DEMO_PROFILES=true` build flag. Default browser builds use account sign-in through the identity provider. The optional local demo remains separate; deployment and account/role provisioning are separate operations.

---

## ⚡ Bruno API Client Integration

All 53 endpoints across the 7 modules are exported to [`bruno/openapi.json`](bruno/openapi.json) for instant import into Bruno.

1. Open **Bruno**.
2. Click **Import Collection** -> **OpenAPI V3 Spec**.
3. Select `bruno/openapi.json` from the repository root.
4. Set the collection environment variable `baseUrl` to `http://localhost:5055` for the host launch profile or `http://localhost:8080` for the Compose API.
5. For detailed authentication and testing workflows, refer to the [Bruno Guide](bruno/README.md).

---

## 📚 Architectural Documentation

- [Communication Architecture & Wolverine Outbox](docs/core-api/communication-architeture.md)
- [Stock & Catalog Definition](docs/core-api/modules/stock/stock-definition.md)
- [User Access & IAM Definition](docs/core-api/modules/user-access/user-access-definition.md)
- [Human Resources Definition](docs/core-api/modules/human-resources/human-resources-definition.md)
- [Customers CRM Definition](docs/core-api/modules/customers/customers-definition.md)
- [Ordering & Checkout Saga Definition](docs/core-api/modules/ordering/ordering-definition.md)
- [Finance & Procurement Definition](docs/core-api/modules/finance/finance-definition.md)
- [Centralized Audit Trail Definition](docs/core-api/modules/audit/audit-definition.md)
