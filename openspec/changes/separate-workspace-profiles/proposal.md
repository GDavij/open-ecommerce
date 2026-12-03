# Separate workspace profiles and administrative authority

## User direction

Gabriel requested a profile for every system part and Administrator access to administrative features only, after identifying the B2C storefront on Field Courier. This supersedes the previous universal Super Administrator menu and backend shortcuts.

## Matrix and design

Thirteen workspaces: Administration, Executive Dashboard, Sales/Orders & Customers, Inventory, Finance, Human Resources, Logistics, Field Courier, Fiscal, Customer Storefront, Billing, Developer Integrations and Audit. Each has an explicit permission ceiling and its own local Keycloak demonstration identity. Administrator has only administration; customer shopping and courier work are distinct. No fall-through dashboard, unconditional storefront access, mutable permission escalation or stale-index navigation.

Local profile switching signs into separate real Keycloak demo identities. It is enabled only by the explicit OPEN_ECOMMERCE_DEMO_PROFILES build flag; normal production account login/provisioning is outside this package. No request header or query parameter asserts a production role. Backend policies remove Administrator business-operation bypasses and enforce workspace boundaries. The suite-only integration actor remains explicitly test-gated and is not an Administrator identity.

Customer catalog/tracking is separate from warehouse/fleet data. Customer checkout/tracking is bound to authenticated email/order ownership; driver reads, handovers and hub joins are bound to the issuer-provided courier identity and do not expose the recipient PIN. Administrative maintenance, developer and billing endpoints use distinct policies. No new employee records, destructive data reset, production deployment, remote push or phone test is authorised by this change.

## Verification

Maintain meaningful profile/matrix, navigation, auth-token isolation and backend allow/deny regressions. Pass all backend suites and relevant Flutter tests/build. Verify all thirteen workspace menus and critical Administrator/Courier/Customer boundaries through Browser MCP in Gabriel's Chrome. Owner: existing Open Ecommerce delivery roadmap TaskNote.
