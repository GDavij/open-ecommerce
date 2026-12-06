# Flutter frontend architecture

## Current shape

The frontend uses **feature-organised presentation and domain-organised API services over shared infrastructure**. Workspace screens remain StatefulWidgets. This is a pragmatic modular, layered frontend, with seams for later vertical slices. It is not a completed MVVM or Clean Architecture migration.

Before this refactor, `features/*/presentation` separated screens, but a single 1,333-line `core/services/api_client.dart` combined authentication, HTTP, JSON conversion and every domain's endpoints. Folder names alone did not give features independent data boundaries. That client has been removed and every consumer migrated.

```text
lib/
  core/
    auth/                        # Account/session verification and permissions
    network/
      api_transport.dart         # Authenticated HTTP and bearer-token access
      api_service.dart           # Shared transport/base-URL dependency
    location/                    # Platform-neutral position source
    models/                      # Existing shared API wire contracts
  domains/
    shipping/
      data/
        shipping_api.dart        # Composes this domain's resource clients
        services/                # Shipments, manifests, hubs, couriers, subscriptions
        telemetry/               # Courier MQTT/HTTP publisher
        realtime/                # Shipping SignalR connection
        push/                    # Conditional browser push adapter
    human_resources/data/        # Collaborators, contracts, applications
    stock/data/                  # Catalog and restock orders
    finance/data/                # Budgets, authorizations, invoices, treasury, tax guides
    invoicing/data/              # Fiscal invoices and annual tax rates
    ordering/data/               # Orders
    audit/data/                  # Audit log reads
    administration/
      application/               # Tenant state
      data/                      # Database administration and tenants
    storefront/data/            # Customer catalog, tracking, quotes and checkout
    developer/data/             # API keys and webhooks
    saas/data/                  # Subscription plans/status/upgrades
    dashboard/data/             # Executive aggregate overview
  features/*/presentation/      # Workspace screens and their current UI state
  shared/                      # Existing shared visual components/layouts
```

Business-domain boundaries and workspace menus have different purposes. Logistics and Field Courier both use Shipping. HR combines HR staff/contracts with Shipping's courier roster. Finance combines its authorization/treasury services with Stock's restock orders. These workflows compose dependencies in the UI; one domain's API implementation does not import another domain's implementation.

The seven existing business API areas represented in the old client have explicit modules. Administration, Storefront, Developer, SaaS and Dashboard retain their existing platform/experience routes separately. This does not add backend bounded contexts. UserAccess sign-in/session infrastructure remains under `core/auth`; no unused Customers/UserAccess CRUD service is invented.

## Domain and resource services

Each domain API composes focused resource clients, generally corresponding to existing controllers. For example:

```dart
final transport = ApiTransport(client: httpClient, session: accountSession);
final shipping = ShippingApi(transport: transport);
final finance = FinanceApi(transport: transport);

await shipping.shipments.getShipments();
await shipping.manifests.getDeliveryManifests();
await finance.budgets.getDepartmentBudgets();
```

These clients share the injected transport. Individual resources are independently injectable as well: the location publisher takes `ShipmentsApi`, and browser push takes `DeviceSubscriptionsApi`. They cannot call arbitrary finance or administration methods through an all-domain client. Multi-resource screens accept the relevant domain API; HR and Finance expose separate optional Shipping/Stock dependencies for their cross-domain workflows.

Resource clients own their endpoint routes, request encoding, response mapping and existing failure defaults. Authentication, token refresh/identity checks and HTTP headers stay in shared infrastructure. The extraction intentionally preserves the previous empty/null/false fallbacks, including currently unsupported HR operations that still return false. Those fallbacks are not new offline data, successful writes or invented functionality.

Domain aggregates are small composition objects, not repositories or a replacement global facade. Do not add all-domain methods to them. Do not add a service/controller pair solely to mirror a backend class name; group methods around a coherent resource or responsibility.

## Dependency direction and security

- Presentation and application workflow code may compose the domain services it needs.
- Domain data code depends on shared transport/authentication and wire contracts; it must not import workspace presentation or another domain's implementation.
- `core/network` and `core/auth` must not import domain services or UI code.
- The backend remains the authorization boundary. A typed client does not grant a role or replace endpoint/assignment policies.
- Normal account requests use API-verified session tokens. Explicit demo mode retains its separate local identity handling and build flag. Profile switches and logout must not reuse the previous identity's token.
- Android uses the same Dart services. Native normal sign-in is still unsupported by the browser-only OIDC adapter; this refactor does not change Android Gradle, SDK, network policy or device permissions.

Architecture tests enforce module/import boundaries. Request-contract and account/profile regressions protect routing, bodies, units, headers and session isolation. The OpenSpec receipt additionally records comparison of all extracted method bodies against the original client.

## Where vertical slices fit

Vertical slices are useful when a feature owns a cohesive workflow from UI event through state/application logic to its data contract. The current presentation folders are a starting point, not proof of complete slices. A later shipment-handover slice, for example, can own its view, state/view model and delivery command while depending on Shipping's public service contract.

Keep a view model or feature controller responsible for loading, user intent and screen state when extracting that logic from widgets. Introduce repositories for actual data coordination such as caching, polling, offline persistence or combining sources. Add a domain/use-case layer when client-side business rules justify it. Avoid empty pass-through layers and duplicating shared Shipping/authentication functionality into each workspace.

Existing shared wire models and broad visual components remain migration seams. Moving those contracts into ownership modules and extracting widget state can follow separately; neither is claimed complete here.

This structure applies the separation of UI/data responsibilities in Flutter's [architecture guide](https://docs.flutter.dev/app-architecture/guide) and its [optional domain-layer guidance](https://docs.flutter.dev/app-architecture/concepts), without imposing a new state-management package.

## Local process ownership

Gabriel's selected runtime is Podman for long-running Open Ecommerce backend and infrastructure services. The existing API entry point is `apis/OpenEcommerceCore/build-for-podman.sh`; it invokes `podman compose`, builds and starts the API/infrastructure stack. Optional scenario doubles have a separate `services/scenario-doubles/compose.yaml`. Bring up only the services needed for the current exercise and keep their configuration local. This refactor checks those Compose definitions without starting the full stack or changing their current port mappings; the broader clean bootstrap remains pending.

Flutter stays in Android Studio or its Flutter CLI. A backend test run can temporarily create several .NET test hosts, scenario processes and compiler workers on the development host. These are short-lived verification tooling, not a reason to start duplicate host API services. Containerised service startup and host test/build tooling are separate concerns. Do not terminate unrelated .NET MCP processes or another project's services during cleanup.
