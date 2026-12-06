# Workspace profiles

Each work area has a dedicated profile. Administrator handles platform administration, tenant selection and access-role inspection; it has no implicit authority over orders, stock, finance, HR, shipping, fiscal work, customer shopping, billing, integrations or the audit ledger. Executive Overview reads aggregate counts only.

The complete UI/issuer mapping is recorded in `demo-profile-identities.json` and the OpenSpec `separate-workspace-profiles/profile-matrix.md`. Sales can read the catalogue as supporting order data. Logistics and HR can read the courier roster; Finance can read procurement requisitions. These supporting API reads do not add another workspace to their menus.

## Enforcement

- Frontend role ceilings bound permission sets. Unknown areas and an empty permission set fail closed; no dashboard fallback is supplied. Permission inspection cannot self-grant a business role.
- Host policies and the MVC workspace boundary enforce the corresponding issuer roles. Administrator is explicitly denied business policies even if its token also contains business scopes. Legacy application session tokens do not bypass the OIDC workspace boundary. Existing session/signup routes remain available.
- Switching a local demo profile signs in its separate issuer account. Tokens are cached by identity, expire before the issuer lifetime, and are discarded when a profile changes during sign-in. Each workspace remounts on profile changes; tenant responses are revision-checked.
- Couriers are linked through the issuer-controlled `courier_id` claim, not a request header, query parameter or display name. Lists, individual tracking, waypoint/delivery writes, manifests, SSE and SignalR groups check assignment. Unlinked drivers receive no assigned parcels. Drivers never receive the recipient verification PIN, and route/body shipment IDs must agree.
- Customers receive a filtered sales catalogue. Checkout email must match the signed email; customer tracking checks the owning order before returning recipient details. Customers cannot access the fleet API.
- Driver registration belongs to HR. Creating an HR record does not fabricate a logged-in profile or claim that an OIDC account was created. Account provisioning remains a separate operation.

## Local demonstration

The normal browser build starts at account sign-in. A separate opt-in build can also expose the local demonstration entry:

```sh
python scripts/security/provision-demo-profiles.py --courier-id EXISTING_SHIPPING_COURIER_UUID
cd apps/open_ecommerce_front
flutter test --dart-define=OPEN_ECOMMERCE_DEMO_PROFILES=true
flutter build web --release --dart-define=OPEN_ECOMMERCE_DEMO_PROFILES=true
```

Provisioning targets the fixed loopback Keycloak instance, reads bootstrap credentials privately from its local container, creates/updates only `profile-` demo users and assigns one workspace role each. The driver assignment is an administrator-editable managed attribute. The existing public realm fixture supplies the local demonstration password; production credentials are neither read nor saved by this workflow. Public metadata and verification receipts contain no credentials or bearer tokens.

The flag defaults to false. When enabled, the gateway offers **Open local demo** explicitly; it does not sign in automatically. During normal account sessions the chooser is locked, the profile inspector shows the current account only, and demo identities cannot replace its token. The chooser is a demonstration tool, not an authorisation grant for signed-in users.

The broad regression actor is named `TestOperator`, carries `test_suite=true`, and is accepted only when the existing test-token seam is explicitly enabled. Normal development authenticates against Keycloak. Header-based test identities are registered in the integration test assembly only.

Browser courier preview receives tracking and does not start device GPS collection. Native-phone GPS, push acceptance and production deployment remain separate work.


## Browser account sign-in

```sh
# Repository root: configure the existing loopback Keycloak realm/client.
python scripts/security/configure-browser-sign-in.py
cd apps/open_ecommerce_front
flutter build web --release
```

The dedicated public client `open-ecommerce-browser` uses authorization code with required S256 PKCE; password and implicit grants are disabled. Its callback and logout URIs are exact loopback URLs for `localhost` / `127.0.0.1`, ports 8080 and 8081, at `/oidc-redirect.html`. The existing demo password-grant client stays separate. Public-client refresh tokens rotate in the local realm.

The client uses `oidc_core` 4.0.0 and `oidc_web_core` 1.2.2. Initialization validates restored sessions before showing a workspace. The API's authenticated, non-cacheable `GET /api/system/v1/Session` returns the validated subject/issuer, display details and assigned roles; the UI does not trust a decoded access token or a local profile selection. One supported workspace role is required. Administrator takes administrative-only precedence; ambiguous business roles and unsupported roles show **No workspace assigned**.

Every normal API request obtains a current account token. A changed/refreshed token is checked with the session endpoint once across concurrent callers before use. Expired or rejected sessions clear account/workspace state; stale responses cannot restore a signed-out account. Sign-out clears local UI state immediately, requests provider logout/revocation and forgets stored tokens even when provider confirmation fails. Ordinary API JWT validation remains subject to the token's lifetime; this does not introduce a server-side JWT denylist.

The maintained browser store requires encrypted token persistence (WebCrypto plus its IndexedDB key); it does not permit plaintext fallback. This protects stored values, not a page compromised by same-origin script execution. The callback is vendored from the matching package, with an app-specific storage prefix, no-referrer policy and same-origin return constraint; its MIT notice is in `third-party/oidc-web-redirect-LICENSE.txt`.

Configuration for a deployed browser build uses `OPEN_ECOMMERCE_API_URL`, `OPEN_ECOMMERCE_OIDC_AUTHORITY` and `OPEN_ECOMMERCE_OIDC_CLIENT_ID` Dart defines. Register the actual HTTPS callback/logout origins with the issuer and align the API's issuer/audience/metadata configuration. HTTPS is required for non-loopback identity providers. Deployment, account creation/role administration, native-phone sign-in and push acceptance remain separate work; no production environment was changed.

Implementation references: [OIDC client usage](https://bdaya-dev.github.io/oidc/oidc-usage/), [matching browser callback source](https://github.com/Bdaya-Dev/oidc/blob/main/packages/oidc_web_core/example/web/redirect.html). Local proof is recorded under `openspec/changes/add-browser-account-sign-in`.
