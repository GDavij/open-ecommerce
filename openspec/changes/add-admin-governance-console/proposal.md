# Administrative Governance Console Backend & OpenSpec

Continue the Open Ecommerce delivery by adding policy-secured (`OE-SEC-001`) administrative governance endpoints for the `Administrator` workspace while preserving `OE-ARCH-001` (zero direct project references between the 9 bounded contexts), `OE-SEC-002` (Administrator remains administrative-only and barred from business operations), and `OE-DOMAIN-001` (clean domain entity naming, no `Payload` suffix).

## Scope

1. **Accounts & Roles (`Core.Modules.UserAccess`):**
   - `GET /api/user-access/v1/Accounts` — list staff and client accounts with optional type, active status, and search filters.
   - `PUT /api/user-access/v1/Accounts/{id}/role` — assign or clear a `BuiltInRoles` role and optional `ECollaboratorSector` assignments on a staff account.
   - `POST /api/user-access/v1/Accounts/{id}/status` — activate or deactivate a staff or client account.
2. **Workspaces / Tenants (`Core.Modules.Shared` + `Core.API`):**
   - `POST /api/system/v1/Tenants` — create a workspace/tenant.
   - `PUT /api/system/v1/Tenants/{id}` — update workspace name, custom domain, contact email, and plan tier.
   - `POST /api/system/v1/Tenants/{id}/status` — activate, trial, or suspend a workspace.
3. **Collaborators / Employees (`Core.API` -> `Core.Modules.HumanResources` + `Core.Modules.UserAccess` via Wolverine `IMessageBus`):**
   - `GET /api/system/v1/Governance/collaborators` — list HR collaborators with active status.
   - `PUT /api/system/v1/Governance/collaborators/{id}` — update collaborator profile/role/branch description.
   - `POST /api/system/v1/Governance/collaborators/{id}/status` — activate or deactivate collaborator access via Wolverine.
4. **Branches / Logistics Hubs (`Core.API` -> `Core.Modules.Shipping` via Wolverine `IMessageBus`):**
   - `GET /api/system/v1/Governance/hubs` — list hubs/branches with optional type/status filters.
   - `POST /api/system/v1/Governance/hubs` — create a hub/branch.
   - `PUT /api/system/v1/Governance/hubs/{id}` — update hub/branch details and operational metrics.
   - `POST /api/system/v1/Governance/hubs/{id}/status` — activate or deactivate a hub/branch.
5. **Customer Registration Governance (`Core.API` -> `Core.Modules.Customers` via Wolverine `IMessageBus`):**
   - `GET /api/system/v1/Governance/customers` — list customer registrations with pagination and search.
   - `GET /api/system/v1/Governance/customers/{id}` — inspect a customer registration dossier.
   - `POST /api/system/v1/Governance/customers/{id}/status` — activate or deactivate a customer registration without exposing business operations (`Ordering`, `Customers` self-service/CRM mutations) to `Administrator`.

All governance endpoints require `AuthPolicies.PlatformOperate` (`Administrator` role). No frontend files under `apps/open_ecommerce_front/` are modified in this backend change.
