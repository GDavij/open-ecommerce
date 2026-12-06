using System;
using Core.Modules.Audit.Domain.Exceptions;

namespace Core.Modules.Audit.Domain.Entities;

internal class AuditLogEntry
{
    public Guid Id { get; init; }
    public DateTime TimestampUtc { get; init; }
    public string ModuleName { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
    public Guid? ActorId { get; init; }
    public string ActorType { get; init; } = string.Empty; // Collaborator, Client, System
    public string? IpAddress { get; init; }
    public string DetailsJson { get; init; } = "{}";
    public Guid? CorrelationId { get; init; }

    private AuditLogEntry()
    {
    }

    public static AuditLogEntry Record(
        string moduleName,
        string action,
        Guid? actorId,
        string actorType,
        string? ipAddress,
        string detailsJson,
        Guid? correlationId = null)
    {
        if (string.IsNullOrWhiteSpace(moduleName) || string.IsNullOrWhiteSpace(action))
            throw new InvalidAuditEntryException("Audit entries need a module and an action.");

        return new AuditLogEntry
        {
            Id = Guid.NewGuid(),
            TimestampUtc = DateTime.UtcNow,
            ModuleName = moduleName,
            Action = action,
            ActorId = actorId,
            ActorType = actorType,
            IpAddress = ipAddress,
            DetailsJson = detailsJson,
            CorrelationId = correlationId
        };
    }
}
