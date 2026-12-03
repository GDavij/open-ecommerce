# Tasks

- [x] Add `proposal.md` and `tasks.md` under `openspec/changes/add-admin-governance-console/`.
- [x] Add `UserAccess` domain methods (`AssignRole`, `SetSectors`, `Activate`, `Deactivate`) and `AccountsController` (`GET`, `PUT {id}/role`, `POST {id}/status`) secured with `AuthPolicies.PlatformOperate`.
- [x] Extend `ITenantContext` / `TenantContext` / `ISaasPlatformService` and `Core.API` `/api/system/v1/Tenants` endpoints for workspace creation, update, and status governance (`Active`, `Trial`, `Suspended`).
- [x] Extend `Shipping` `LogisticsHub` entity and Wolverine handlers for hub detail updates and status activation/deactivation.
- [x] Extend `Customers` `Customer` entity and Wolverine handlers for administrative registration status governance (`Active`, `Inactive`, `Suspended`).
- [x] Extend `HumanResources` / `UserAccess` Wolverine handlers for administrative collaborator listing, profile/role/branch update, and activation/deactivation.
- [x] Add `Core.API/Controllers/GovernanceController.cs` secured with `AuthPolicies.PlatformOperate` dispatching via Wolverine `IMessageBus` (`OE-ARCH-001`).
- [x] Add unit and integration tests covering governance endpoints, `OE-SEC-001` / `OE-SEC-002` authorization boundaries, and OpenAPI schema export (`docs/openapi/openapi.json` and `bruno/openapi.json`).
- [x] Run `dotnet test` across all 11 test projects in `apis/OpenEcommerceCore` and verify 100% pass rate (`OE-TEST-001`).

## Verified result

- **373 passed, 0 failed, 0 skipped** across all 11 test projects in `apis/OpenEcommerceCore`.
- Both `docs/openapi/openapi.json` and `bruno/openapi.json` regenerated and verified via `SwaggerIntegrationTests`.
