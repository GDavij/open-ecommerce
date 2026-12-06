# Refactor Flutter domain API services

Gabriel requested domain API services with coherent controller/resource grouping and asked whether feature-oriented vertical slices fit this frontend. The current app has feature-organised StatefulWidget screens, shared wire models and a 1,333-line all-domain API client that combines authentication, HTTP, serialization and endpoints.

Keep the workspace feature screens. Introduce business-domain data modules containing focused resource API services, with one common authenticated HTTP transport underneath. Shipping is shared by Logistics and Courier; workspace names do not define backend domain boundaries. Separate platform APIs such as Administration, SaaS, Developer, Storefront and Dashboard according to their existing routes. Do not invent a Customers endpoint service where the current client has none.

Migrate every client consumer and injection seam, including browser push, tenant state, telemetry and request/authentication tests. Remove the old all-domain client rather than preserve a production facade. Existing shared wire models and widget state management remain; this is a domain-data modularisation that supports future vertical slices, not a claim to complete MVVM/Clean Architecture.

Preserve endpoint routes, request/response conversion, current fallback behaviour, permission checks and account/demo identity isolation. Keep API resource clients independently injectable through the shared transport. Domain-specific integrations belong to their domain module; shared networking/authentication/location primitives remain infrastructure.

No backend API, SDK/Gradle/IDE setup, device operation, production deployment, remote push or unrelated bootstrap/Franca work is included.
