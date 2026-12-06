using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Suppliers;

public class SupplierDeletedIntegrationEvent
{
    public Guid Id { get; init; }

    public static SupplierDeletedIntegrationEvent CreateEvent(Guid id)
    {
        return new SupplierDeletedIntegrationEvent
        {
            Id = id
        };
    }
}
