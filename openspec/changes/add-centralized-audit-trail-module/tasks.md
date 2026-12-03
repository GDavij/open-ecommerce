## 1. Project Setup
- [x] 1.1 Create `Core.Modules.Audit` project and EF Core `AuditContext`
- [x] 1.2 Model `AuditLogEntry` entity and generate initial EF migration

## 2. Consumers & Controllers
- [x] 2.1 Implement generic/polymorphic `AuditLogConsumer` listening to published system events
- [x] 2.2 Implement `SearchAuditLogsQuery` and handler
- [x] 2.3 Expose `AuditLogsController` with auditor-role authorization

## 3. Tests
- [x] 3.1 Unit test verifying that audit log entries cannot be updated or deleted
- [x] 3.2 Integration test: dispatch an event in another module -> verify entry appears in Audit DB
