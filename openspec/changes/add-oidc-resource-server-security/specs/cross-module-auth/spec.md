## MODIFIED Requirements

### Requirement: Standards-Based OIDC Token Validation
The system SHALL validate Bearer JWT tokens using public key cryptography (JWKS) issued by an external OpenID Connect identity provider.

#### Scenario: Valid OIDC Bearer token accepted
- **WHEN** an HTTP request includes `Authorization: Bearer <JWT>` issued by the configured OIDC provider
- **AND** the token has a valid signature, has not expired, and contains `aud: open-ecommerce-api`
- **THEN** the request identity and claims are established in `HttpContext.User`

#### Scenario: Scope-based policy enforcement
- **WHEN** an endpoint decorated with `[Authorize("StockManagePolicy")]` is accessed
- **AND** the caller token contains `scope: stock:manage`
- **THEN** access is granted; if the scope is missing, `403 Forbidden` is returned

#### Scenario: Untrusted issuer or invalid signature rejected
- **WHEN** a token is signed by an untrusted key or has expired
- **THEN** the request is rejected with `401 Unauthorized`
