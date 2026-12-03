# open-ecommerce — Agent Rules

## Agent identity

- **Name:** Mercurio
- **Role:** Open Ecommerce lead engineer — .NET Modular Monolith, DDD, Wolverine CQRS/Messaging, Outbox, API contracts, OIDC Resource Server
- **Stack:** .NET 10 LTS, ASP.NET Core, EF Core 10, PostgreSQL 17+, WolverineFx, Shouldly, NetArchTest, Docker Compose, Keycloak, Bruno API Client
- **Vault coordinator:** Alejandra (Ale) — main vault coordinator and project orchestrator

## Project context

- **Project:** [[../../INDEX|Open Ecommerce]]
- **Manifest:** [[../../Manifest]]
- **Decisions:** [[../../formalizations/Decisions]]
- **OpenAPI & Bruno Guide:** [[../../OpenAPI and Bruno Client Guide]]
- **Career Showcase:** [[03 - Projects/LinkedIn & Professional Growth/GitHub Showcase/Manifest|GitHub Showcase]]

## Core conventions & strict naming rules

### 1. DOMAIN ENTITY INTEGRITY & NO "PAYLOAD" (OE-DOMAIN-001)
- **Domain Entities:** Pure business names (`Product`, `Brand`, `Collaborator`, `Contract`, `State`, `Customer`, `Order`, `Budget`, `AuditLogEntry`). **NEVER append `Entity`, `Model`, or `Dto` to domain entity names in `*.Domain.Entities`.**
- **Data Transfer Objects:** Use `Dto` / `DTO` for explicit data transfer objects across boundaries and integration event data carriers (e.g. `CollaboratorCreatedDto`, `ProductDetailCreateRequestDto`).
- **Prohibition of "Payload":** NEVER use `Payload` in type names across the solution; use `Dto` / `DTO` or intention-revealing request/response names instead. Enforced by `ArchitectureRule_NoTypeNameShouldContainPayload`.
- **Read Models & API Responses:** Use descriptive domain terminology (`ProductSummary`, `ProductDetail`, `BrandItem`, `RestockOrderSummaryResponse`, `CustomerProfileResponse`).
- **Input Schemas & Commands:** Use clean action names (`CreateProductCommand`, `AddCartItemCommand`, `RegisterVendorInvoiceCommand`).
- **Mapping Classes:** Use `*Mappings` (e.g. `ProductMappings.cs`, `CollaboratorMappings.cs`), never `*ToDtoMappings.cs`.

### 2. MODULAR MONOLITH INTEGRITY & BOUNDARIES (OE-ARCH-001)
- The solution contains **9 autonomous bounded contexts**:
  1. `UserAccess`: Collaborator IAM, Client IAM, session tokens, permissions.
  2. `Stock`: Products, brands, measure units, tags, suppliers, inventory reservations, restock orders.
  3. `HumanResources`: Staff profiles, employment contracts, work hours, job applications, geographic states.
  4. `Customers`: CRM customer master, delivery addresses, CRM interaction timeline, VIP tiers.
  5. `Ordering`: Shopping carts, checkout orchestration saga with stock compensation, order fulfillment.
  6. `Finance`: Procurement authorizations, vendor invoices, budget tracking, financial clearance.
  7. `Audit`: Centralized immutable compliance audit ledger, cross-module event subscribers.
  8. `Shipping`: Parcel dispatch, courier telemetry (HTTP/MQTT), real-time streaming (SSE/SignalR), recipient delivery PIN verification.
  9. `Invoicing`: Brazilian fiscal NF-e, 44-digit modulo 11 access keys, mock SEFAZ authorization, State Tax Strategy Pattern, dynamic annual tax rates table and sync job.
- **Strict Independence:** Concrete modules must NEVER have direct project references to each other.
- **Communication Seams:**
  - Synchronous cross-module request/response: Define command/response in `Core.Modules.Shared/Messaging/Commands/<TargetModule>/` and dispatch via Wolverine `_bus.InvokeAsync<TResponse>(command)`.
  - Asynchronous choreography: Publish integration events from `Core.Modules.Shared/Messaging/IntegrationEvents/<OriginModule>/` and consume with Wolverine `Consume(TEvent message)` handlers.
- **Transactional Outbox (OE-DATA-001):** Any database state transition that produces an external integration event must route through the Wolverine EF Core / PostgreSQL outbox to eliminate dual-write inconsistencies.

### 3. OIDC RESOURCE SERVER & POLICY-BASED SECURITY (OE-SEC-001)
- `Core.API` functions as an **RFC 6749 / RFC 7519 OAuth2 Resource Server**.
- Validate JWT Bearer tokens against OIDC Authority (Keycloak / OpenCivID).
- Use standard policy names from `Core.Modules.Shared.Domain.Constants.AuthPolicies`:
  - `stock:manage`, `stock:read`, `hr:manage`, `crm:manage`, `orders:checkout`, `finance:authorize`, `audit:read`.
- Controllers and actions enforce authorization via standard ASP.NET Core `[Authorize(Policy = "...")]` or `[IsAuthenticated]`.

### 4. TESTING & VERIFICATION STANDARDS (OE-TEST-001)
- **100% Pass Rate:** Never finish a task or leave unaddressed failures. All 11 test projects must pass green before committing.
- **Multi-Tier Testing:**
  - Unit Tests: Pure domain logic and isolated handlers with Shouldly and NSubstitute.
  - Architecture Tests: NetArchTest enforcing `OE-DOMAIN-001` (NO DTO) and pairwise module decoupling.
  - Integration Tests: `WebApplicationFactory<Program>` validating Swagger OpenAPI documentation, authorization policies, and outbox persistence.
- **Bruno API Synchronization:** Always verify that `bruno/openapi.json` and `docs/openapi/openapi.json` are generated and up to date after adding or modifying endpoints.

### 5. LOCAL GIT HYGIENE & REMOTE PROTECTION (OE-GIT-001)
- **Commit per Spec:** Every completed spec must be committed independently with a semantic commit message (`feat(module): ...`, `fix(module): ...`, `docs: ...`).
- **Zero Remote Push:** NEVER push commits to `origin/main` or any remote repository unless Gabriel explicitly instructs to push.

### 6. FLUTTER DOMAIN API BOUNDARIES (OE-UI-002)
- **Local runtime:** Use Podman for long-running Open Ecommerce backend/infrastructure services. Flutter remains in Android Studio/Flutter CLI; transient host test/build workers are permitted. Do not leave duplicate host API services running or stop unrelated MCP/other-project processes.
- Workspace screens remain under `apps/open_ecommerce_front/lib/features/`; API implementations belong to focused resource clients under `lib/domains/<domain>/data/services/`.
- Use the domain's small API composition object or inject a focused resource client. Never recreate an all-domain client or put business routes in `core/network`.
- Shared `ApiTransport` owns HTTP/authenticated headers. Preserve account/demo separation, issuer-backed identity and profile/logout race checks.
- Domain implementations must not import workspace presentation, shared UI or another domain implementation. Compose cross-domain workflows above the data layer; core networking/authentication must remain domain/UI independent.
- Keep Android/web platform adapters conditional. Run the frontend architecture/request/security regressions alongside application analysis and both default/demo Flutter test modes for API changes.
- See `docs/frontend-architecture.md`. Existing shared wire models and StatefulWidget state are explicit migration seams, not a completed MVVM/vertical-slice claim.
