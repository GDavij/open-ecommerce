## 1. Preparation
- [x] 1.1 Inventory every `IPublishEndpoint`, `IRequestClient<T>`, `IConsumer<T>` and `AddMassTransit` usage and write the list in the PR description
- [x] 1.2 Add `WolverineFx` and `WolverineFx.RabbitMQ` (verify current versions on NuGet)

## 2. UserAccess (owns consumers)
- [x] 2.1 Convert the 5 messaging command and 5 query consumers to Wolverine handlers
- [x] 2.2 Replace `AddUserAccessConsumers` with handler assembly registration
- [x] 2.3 Update UserAccess tests

## 3. Stock
- [x] 3.1 Replace `IPublishEndpoint` with `IMessageBus` in handlers
- [x] 3.2 Update Stock tests (`IPublishEndpoint` substitutes become `IMessageBus`)

## 4. HumanResources
- [x] 4.1 Replace `IPublishEndpoint` and `IRequestClient<T>` in handlers and the `IsAuthenticated` decorator
- [x] 4.2 Decouple domain from messaging with ICollaboratorAccessBridge and route via IMessageBus

## 5. Host and cleanup
- [x] 5.1 Replace `AddMassTransit` in `Program.cs` with `UseWolverine` and RabbitMQ configuration
- [x] 5.2 Remove MassTransit packages from all `.csproj`
- [x] 5.3 Document queue naming and drain old MassTransit queues before first run

## 6. Verify
- [x] 6.1 `dotnet build` and `dotnet test` green
- [x] 6.2 Integration check with RabbitMQ: publish an event and invoke one cross-module query
