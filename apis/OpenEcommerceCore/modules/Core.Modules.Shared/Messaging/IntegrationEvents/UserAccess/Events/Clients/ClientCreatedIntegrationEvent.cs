using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.UserAccess.Events.Clients;

public class ClientCreatedIntegrationEvent
{
    public Guid ClientId { get; init; }
    public Guid ClientModuleId { get; init; }
    public string Email { get; init; } = default!;
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public DateTime CreatedAt { get; init; }

    public static ClientCreatedIntegrationEvent CreateEvent(
        Guid clientId,
        Guid clientModuleId,
        string email,
        string? firstName,
        string? lastName,
        DateTime createdAt)
    {
        return new ClientCreatedIntegrationEvent
        {
            ClientId = clientId,
            ClientModuleId = clientModuleId,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            CreatedAt = createdAt
        };
    }
}
