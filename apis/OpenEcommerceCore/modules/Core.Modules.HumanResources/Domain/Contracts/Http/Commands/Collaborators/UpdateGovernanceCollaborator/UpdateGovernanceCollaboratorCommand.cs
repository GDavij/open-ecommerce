using System;

namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.UpdateGovernanceCollaborator;

public record UpdateGovernanceCollaboratorCommand(
    Guid CollaboratorId,
    string? FirstName,
    string? LastName,
    string? Description,
    int? Age,
    string? Email,
    string? Phone);
