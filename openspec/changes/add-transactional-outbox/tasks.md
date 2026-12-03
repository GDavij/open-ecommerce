## 1. Configure
- [x] 1.1 Add `WolverineFx.EntityFrameworkCore` and `WolverineFx.Postgresql`
- [x] 1.2 Enable EF Core transactional middleware and outbox per module context
- [x] 1.3 Generate migrations for outbox tables (one per module database)

## 2. Apply
- [x] 2.1 Make handlers that publish events use the transactional outbox (Stock first)
- [x] 2.2 Repeat for UserAccess and HumanResources

## 3. Verify
- [x] 3.1 Test: commit delivers exactly one event
- [x] 3.2 Test: rollback delivers none
- [x] 3.3 Manual: stop RabbitMQ, perform an action, restart, event arrives
