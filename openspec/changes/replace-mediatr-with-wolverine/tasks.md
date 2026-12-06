## 1. Prepare
- [x] 1.1 List all `IRequest`, `IRequestHandler`, `INotification` and `IMediator` usages
- [x] 1.2 Define the Wolverine validation middleware equivalent to the current pipeline behaviour

## 2. Convert per module (one PR each)
- [x] 2.1 UserAccess: handlers, controllers, tests
- [x] 2.2 Stock: handlers, controllers, tests
- [x] 2.3 HumanResources: handlers, controllers, tests

## 3. Cleanup
- [x] 3.1 Remove `MediatR` packages and `AddMediatR` registrations
- [x] 3.2 Update `docs/core-api/communication-architeture.md` (it names MediatR and MassTransit)

## 4. Verify
- [x] 4.1 `dotnet build` and `dotnet test` green
- [x] 4.2 Smoke test one command and one query end to end per module
