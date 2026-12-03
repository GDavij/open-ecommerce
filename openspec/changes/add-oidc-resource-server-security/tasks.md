## 1. Package & Configuration
- [x] 1.1 Add `Microsoft.AspNetCore.Authentication.JwtBearer` to `Core.API`
- [x] 1.2 Configure `AddAuthentication().AddJwtBearer()` with OIDC Authority and Audience in `Program.cs`
- [x] 1.3 Add Keycloak container service and realm JSON to `docker-compose.yml`

## 2. Authorization Policies
- [x] 2.1 Define scope-based policies (`stock:manage`, `hr:manage`, `crm:manage`, `orders:checkout`)
- [x] 2.2 Replace custom `IsAuthenticated` and `IsAllowed` attributes with `[Authorize(Policy = "...")]` on all controllers
- [x] 2.3 Remove legacy symmetric `JWT` package references

## 3. Tests & Verification
- [x] 3.1 Integration tests using `WebApplicationFactory` with mock JWT claims to verify 200, 401, and 403 responses
