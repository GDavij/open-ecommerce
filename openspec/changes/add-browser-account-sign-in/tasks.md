# Tasks

- [x] Add a standards-based browser OIDC adapter and normal sign-in gateway; no application password collection.
- [x] Bind normal sessions to authenticated account/workspace claims and prevent arbitrary demo switching during account sessions.
- [x] Handle restoration, refresh, expiry, rejected sign-in and sign-out; clear stale identity/workspace data.
- [x] Register the explicit local callback/logout URLs and preserve the separate opt-in demonstration mode.
- [x] Pass meaningful session/profile tests, all eleven backend suites, Flutter checks and release builds.
- [x] Verify real local account sign-in, restricted workspaces, reload and sign-out in personal Chrome through Browser MCP; save sanitised evidence and commit locally.

## Verified result

- 365 backend tests across all eleven projects, including the authenticated/no-store Session endpoint, own-identity response, ignored role headers, unknown-role denial and exported schema.
- 101 Flutter tests pass in each mode (normal/default and explicit demo). Application analysis and both release builds pass. Unit/widget cases cover all role mappings, admin precedence, ambiguous/unknown roles, signed-account chooser locking, expiry, logout races, refresh coalescing, token isolation, provider retry and explicit demo entry.
- Personal Chrome through Browser MCP verifies authorization code plus S256 PKCE/state/nonce; password entry stays at Keycloak. Normal Administrator, Driver and Customer accounts open their assigned workspaces, restore after reload, reject unrelated access and sign out. Invalid credentials and cancelled sign-in stay outside a workspace. Refresh and refresh-token denial after logout were observed.
- Final normal build restores Customer and opens Administrator with administration-only navigation. The demo-enabled build verifies all thirteen menus and also locks its chooser when a normal account signs in. Temporary 60-second token lifetime used for refresh verification was restored to the explicit 300-second normal-client setting.
- `evidence/browser-account-flow.json`, `regression-verification.json` and `local-issuer-client.json` contain sanitised receipts. `sign-in-gateway.jpg` and `customer-account.jpg` capture the final normal build. Administrator screenshots repeatedly exceeded Browser MCP's five-second capture limit; its DOM/API verification passed. No missing screenshot is represented as saved.
- Both OpenAPI exports match and include the Session contract. The matching callback's MIT notice is preserved under `docs/security/third-party/`.

Normal preview: `http://127.0.0.1:8080/`; explicit demo preview: `http://127.0.0.1:8081/`. No remote push, production deployment, phone test, external payment/fiscal call or application-data reset. Deployment/TLS registration, account lifecycle administration and native sign-in remain separate.
