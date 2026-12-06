## 1. Implementation
- [x] 1.1 Create `SignUpClientCommand`, `SignUpClientCommandValidator`, and `SignUpClientCommandHandler`
- [x] 1.2 Create `ClientsController` with `/session` and `/signup` routes
- [x] 1.3 Add `ClientCreatedIntegrationEvent` to `Core.Modules.Shared/Messaging`
- [x] 1.4 Wire `ClientsController` into `AddUserAccessControllers` extension

## 2. Tests & Verification
- [x] 2.1 Unit tests for `SignUpClientCommandHandler` (success, duplicate email, invalid password)
- [x] 2.2 Integration test: signup -> login -> receive valid JWT
