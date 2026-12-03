[Return To Index](../../README.md)

# Modular Monolith Communication Architecture

The Open Ecommerce platform operates as a clean **Modular Monolith** with 7 autonomous bounded contexts (`UserAccess`, `Stock`, `HumanResources`, `Customers`, `Ordering`, `Finance`, `Audit`).

Communication across the platform is strictly divided into two paradigms:
1. **In-Process CQRS & Mediator Calls**
2. **Asynchronous Event Choreography with Transactional Outbox**

---

## 1. In-Process CQRS Dispatch (`WolverineFx`)

All HTTP controller endpoints forward requests directly to in-process handlers via Wolverine:

```csharp
var response = await _bus.InvokeAsync<CreateProductCommandResponse>(command, cancellationToken);
```

- **Benefits:** Zero serialization overhead, compile-time type safety, and automatic pipeline validation via FluentValidation.
- **Cross-Module Queries:** When a module requires a synchronous query from another bounded context (e.g., Ordering requesting an atomic stock hold from Stock), it invokes an internal contract defined in `Core.Modules.Shared/Messaging/Commands/<TargetModule>/`. Concrete modules never reference foreign DbContexts or database schemas.

---

## 2. Asynchronous Integration Events & Transactional Outbox (`OE-DATA-001`)

When entity state transitions require downstream effects in other modules, the originating module publishes an **Integration Event**:

```csharp
await _bus.PublishAsync(new OrderPaidIntegrationEvent(order.Id, order.CustomerId, order.TotalAmount, DateTime.UtcNow));
```

### The Transactional Outbox Pattern
Directly publishing messages to a network broker (RabbitMQ) within a database transaction creates dual-write risks:
- If the database commits but the network broker is unreachable, messages are lost.
- If the message is dispatched but the database rollback occurs, phantom events trigger downstream side-effects.

To guarantee **at-least-once delivery**, Open Ecommerce uses Wolverine's native PostgreSQL and EF Core outbox:
1. The integration event is persisted to the local PostgreSQL database table (`wolverine_messages`) inside the **exact same database transaction** as the entity update.
2. If the transaction commits, the message is guaranteed to be stored.
3. Wolverine's background worker processes the outbox table and forwards the event to the external broker (RabbitMQ) with automatic retry and backoff policies.

```text
+-------------------------------------------------------------------------+
| Module DbContext Transaction                                            |
|                                                                         |
|  1. UPDATE orders SET status = 'Paid'                                   |
|  2. INSERT INTO wolverine_messages (OrderPaidIntegrationEvent payload)  |
|                                                                         |
|  COMMIT TRANSACTION (Atomic)                                            |
+-------------------------------------------------------------------------+
                                    |
                                    v (Background Outbox Dispatcher)
                         [RabbitMQ Message Broker]
                                    |
             +----------------------+----------------------+
             |                                             |
             v                                             v
+------------------------+                    +------------------------+
| Stock Module           |                    | Audit Module           |
| DecrementStockConsumer |                    | AuditLogConsumer       |
+------------------------+                    +------------------------+
```

---

## 3. Communication Patterns Summary

| Pattern | Mechanism | Example Use Case |
| :--- | :--- | :--- |
| **In-Process Command** | `_bus.InvokeAsync<TResponse>(cmd)` | HTTP requests mapped to module command handlers. |
| **Cross-Module Request** | `_bus.InvokeAsync<TResponse>(sharedCmd)` | Ordering invoking Stock reservation hold during checkout. |
| **Domain Events** | In-memory notification | Aggregate root notifying local module handlers of state change. |
| **Integration Events** | `_bus.PublishAsync(evt)` via Outbox | Order paid event triggering inventory decrement and audit recording. |
| **Compensating Saga** | Multi-step Wolverine orchestration | Checkout releasing reserved stock holds if payment fails. |

---

## 4. Bounded Context Index

1. [User Access Module](./modules/user-access/user-access-definition.md)
2. [Stock & Catalog Module](./modules/stock/stock-definition.md)
3. [Human Resources Module](./modules/human-resources/human-resources-definition.md)
4. [Customers CRM Module](./modules/customers/customers-definition.md)
5. [Ordering Module](./modules/ordering/ordering-definition.md)
6. [Finance Module](./modules/finance/finance-definition.md)
7. [Audit Module](./modules/audit/audit-definition.md)
