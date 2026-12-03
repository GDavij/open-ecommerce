## Why
While `CreateClientSessionCommandHandler` was written in `Core.Modules.UserAccess/Application/Http/Commands/Clients/CreateClientSession/`, there is no HTTP controller exposing it. Furthermore, there is no self-service sign-up endpoint for customers. E-commerce customers cannot register or log in.

## What Changes
- Add `ClientsController` at `/api/v1/user-access/clients` exposing:
  - `POST /session`: client authentication using `CreateClientSessionCommand`.
  - `POST /signup`: self-service customer registration (`SignUpClientCommand`).
- Implement `SignUpClientCommandHandler` with email uniqueness validation, password hashing, and client entity persistence in `UserAccessContext`.
- Publish `ClientCreatedIntegrationEvent` upon registration to allow CRM and notification services to react.
- Register `ClientsController` in `Core.API` / `AddUserAccessControllers`.

## Capabilities
### New Capabilities
- `client-session`: HTTP login and self-service registration for store customers.

### Modified Capabilities
- `client-session`: closes the missing HTTP controller defect.

## Impact
`Core.Modules.UserAccess/API/Controllers/ClientsController.cs`, `SignUpClientCommand` and validator, `Core.API/Program.cs`.
