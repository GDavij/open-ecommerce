using System;
using System.Collections.Generic;
using Core.Modules.Shared.Domain.BusinessHierarchy;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Dtos;

public record CollaboratorCreatedDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string? LastName { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public List<ECollaboratorSector> Sectors { get; init; } = [];
    public bool IsAdmin { get; init; }
    public string? Role { get; init; }
}
