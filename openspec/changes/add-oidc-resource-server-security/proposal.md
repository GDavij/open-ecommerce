## Why
Currently, Open Ecommerce generates and validates tokens using custom symmetric encryption keys (`USER_ACCESS_JWT_SECURITY_KEY`, `USER_ACCESS_DERIVATION_SECURITY_KEY`) and custom decorators (`IsAuthenticated`, `IsAllowed`). This custom security model does not comply with modern enterprise standards (OAuth2 RFC 6749, OpenID Connect Core, and JWT RFC 7519). Furthermore, it fails to demonstrate interoperability with sovereign identity platforms like [[03 - Projects/OpenCivID/Manifest|OpenCivID]] or Keycloak.

## What Changes
- Transform `Core.API` into a standard **RFC 6749 / RFC 7519 OAuth2 Resource Server**.
- Replace the legacy `JWT` package with `Microsoft.AspNetCore.Authentication.JwtBearer`.
- Configure JWT Bearer authentication to validate tokens against an external OpenID Connect Security Token Service (Keycloak or OpenCivID):
  - Validates Issuer, Audience (`open-ecommerce-api`), and signature using JWKS (`/.well-known/openid-configuration`).
- Implement fine-grained ASP.NET Core Policy-based authorization driven by OAuth2 scopes and claims:
  - `Scope: stock:manage`, `Scope: stock:read`
  - `Scope: hr:manage`, `Scope: hr:collaborators:write`
  - `Scope: ordering:checkout`
  - `Scope: finance:authorize`
- Replace the custom `IsAuthenticated` / `IsAllowed` action filter decorators with native `[Authorize(Policy = "...")]`.
- Provide a ready-to-run Keycloak realm export in the local Docker Compose environment.

## Capabilities
### New Capabilities
- `oidc-security`: standards-compliant OpenID Connect / OAuth2 Resource Server security.

### Modified Capabilities
- `cross-module-auth`: replaces custom symmetric token validation with standard OIDC JWT Bearer authentication.

## Impact
`Core.API/Program.cs`, controllers across all modules, `docker-compose.yml` (Keycloak service), `.env.example`.
