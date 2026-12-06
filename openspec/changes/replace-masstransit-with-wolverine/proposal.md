## Why
MassTransit v9+ moved to a commercial licence. The repo uses 8.1.3 (Apache 2.0), which is frozen, so there are no future fixes or .NET 10 guarantees. Messaging is central here: `IPublishEndpoint` appears in handlers and `IRequestClient` in handlers, decorators and even a domain entity.

## What Changes
- Replace MassTransit + MassTransit.RabbitMQ with Wolverine (`WolverineFx`, `WolverineFx.RabbitMQ`) as the messaging layer, keeping RabbitMQ as the transport.
- Replace `IPublishEndpoint.Publish` with Wolverine `IMessageBus.PublishAsync`.
- Replace `IRequestClient<T>` request/response with Wolverine `IMessageBus.InvokeAsync<TResponse>`.
- Replace MassTransit consumers (UserAccess `Add*Consumers`) with Wolverine message handlers.
- Keep message contracts in `Core.Modules.Shared/Messaging` unchanged to limit the blast radius.
- Update tests that substitute `IPublishEndpoint`.
- Out of scope: MediatR replacement, transactional outbox, removal of `IRequestClient` from the domain entity (separate changes).

## Capabilities
### New Capabilities
- (none)

### Modified Capabilities
- `module-messaging`: transport library and request/response mechanism.

## Impact
About 53 files reference MassTransit (UserAccess 27, Stock 16, HumanResources 10, plus tests), `Program.cs`, `.csproj` files. Depends on `upgrade-dotnet-10-toolchain`. Should be done before `add-transactional-outbox`.
