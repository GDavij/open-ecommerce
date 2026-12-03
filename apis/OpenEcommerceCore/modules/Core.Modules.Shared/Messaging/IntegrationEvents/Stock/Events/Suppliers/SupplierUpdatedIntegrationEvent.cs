using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Suppliers;

public class SupplierUpdatedIntegrationEvent
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string? Phone { get; init; }

    public static SupplierUpdatedIntegrationEvent CreateEvent(Guid id, string name, string email, string? phone)
    {
        return new SupplierUpdatedIntegrationEvent
        {
            Id = id,
            Name = name,
            Email = email,
            Phone = phone
        };
    }
}
