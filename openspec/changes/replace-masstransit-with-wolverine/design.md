## Context
Messaging has two shapes: fire-and-forget integration events and request/response queries across modules. Both currently go through MassTransit over RabbitMQ.

## Decisions
- **Wolverine as bus, RabbitMQ as transport.** Wolverine is MIT licensed, supports RabbitMQ and an EF Core outbox, and can also act as in-process mediator, which enables a later MediatR removal without a second library.
- **Contracts stay in Shared.** Event and query record types do not change; only senders and handlers change, so the module boundary stays identical.
- **Request/response via `InvokeAsync`.** For in-process local handlers this is a direct call; Wolverine routes to RabbitMQ only when a remote route is configured. Cross-module queries remain local first, which is simpler than the current bus round trip.
- **Handler discovery by convention.** Wolverine discovers handlers by naming/assembly scan; register each module assembly explicitly in `UseWolverine` to preserve module ownership.
- **Alternatives rejected:** staying on MassTransit 8 (frozen), Rebus (no unified mediator/outbox), writing a custom bus (cost).

## Risks and Trade-offs
- Behavioural differences in retry/error queues: configure policies explicitly and test.
- Naming of RabbitMQ queues changes from kebab-case endpoint names; document the new convention and drain old queues before cut-over.
- Tests that mock `IPublishEndpoint` must mock `IMessageBus`.

## Migration Plan
1. Add Wolverine alongside MassTransit behind no feature flag, migrate one module at a time (UserAccess first, it owns most consumers).
2. Remove MassTransit packages only after all three modules and tests pass.
3. Roll back by reverting the change; no data migration is involved.
