using System.Linq;
using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.HumanResources.Domain.Extensions;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Dtos;

namespace Core.Modules.HumanResources.Domain.Mappings;

internal static class CollaboratorMappings
{
    public static CollaboratorCreatedDto MapToCreatedDto(this Collaborator collaborator, string password, bool isAdmin, string? role = null)
    {
        return new CollaboratorCreatedDto
        {
            Id = collaborator.Id,
            FirstName = collaborator.FirstName,
            LastName = collaborator.LastName,
            Email = collaborator.Email,
            Password = password,
            Sectors = collaborator.Contracts.WhereValidContracts().Select(c => c.Sector).ToList(),
            IsAdmin = isAdmin,
            Role = string.IsNullOrWhiteSpace(role) ? null : role.Trim()
        };
    }

    public static CollaboratorUpdatedDto MapToUpdatedDto(this Collaborator collaborator, string? password)
    {
        return new CollaboratorUpdatedDto
        {
            Id = collaborator.Id,
            Email = collaborator.Email,
            Password = password
        };
    }
}
