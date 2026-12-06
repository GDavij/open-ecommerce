# Tasks

- [x] Define and implement the thirteen-profile matrix, administrative workspace and bounded permissions.
- [x] Align global actions, permission inspection and profile-switch navigation; remove fake driver login creation.
- [x] Bind local demo profiles to distinct Keycloak identities and isolate cached tokens/data.
- [x] Enforce backend administrative, business, customer and courier boundaries.
- [x] Pass backend and Flutter regression checks and release build.
- [x] Verify all profile menus and core role denials in personal Chrome; save evidence and update the existing owner.

## Verification evidence

- `evidence/regression-verification.json`: 364 backend tests across all eleven suites, 88 Flutter tests, default-disabled demo checks, clean application analysis and release build; source log hashes retained.
- `evidence/live-api-verification.json`: 169 allow/deny checks using normal Keycloak JWTs, plus assignment/PIN, customer-email, anonymous, maintenance and impersonation denials. No test auth registered in the live API.
- `evidence/issuer-identities.json`: all thirteen separate identities have one workspace role, matching signed email and the server-owned courier assignment.
- `evidence/browser-profile-checks.json`: all thirteen workspace menus in personal Chrome through Browser MCP; final bundle hash matches the build. Administrator, Courier, Customer and read-only permissions captured in four JPEGs.
- Both OpenAPI exports refreshed identically. Audit query registration and the initially absent ledger schema were restored while verifying its new dedicated workspace; initialisation is additive and retains existing records.

Local demo only. Production sign-in/provisioning, native-phone GPS and push acceptance remain outside this implementation. Existing application data was not reset; no remote push or production deployment.
