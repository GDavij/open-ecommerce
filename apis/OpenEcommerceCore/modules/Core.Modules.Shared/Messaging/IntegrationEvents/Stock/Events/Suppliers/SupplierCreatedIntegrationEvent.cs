using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Suppliers;

public class SupplierCreatedIntegrationEvent
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string? Phone { get; init; }

    public static SupplierCreatedIntegrationEvent CreateEvent(Guid id, string name, string email, string? phone)
    {
        return new SupplierCreatedIntegrationEvent
        {
            Id = id,
            Name = name,
            Email = email,
            Phone = phone
        };
    }
}
