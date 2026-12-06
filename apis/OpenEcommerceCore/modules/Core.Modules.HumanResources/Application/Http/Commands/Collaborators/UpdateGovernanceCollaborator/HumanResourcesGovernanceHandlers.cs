using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.UpdateGovernanceCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators;
using Core.Modules.HumanResources.Domain.Contracts.Services;
using Core.Modules.HumanResources.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Modules.HumanResources.Application.Http.Commands.Collaborators.UpdateGovernanceCollaborator;

/// <summary>
/// Wolverine handlers for administrative collaborator governance.
/// </summary>
public sealed class HumanResourcesGovernanceHandlers
{
    public static Task<SearchCollaboratorsQueryResponse?> Handle(
        UpdateGovernanceCollaboratorCommand command,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
        HandleCore(
            command,
            services.GetRequiredService<IHumanResourcesContext>(),
            services.GetRequiredService<ICollaboratorAccessBridge>(),
            cancellationToken);

    internal static async Task<SearchCollaboratorsQueryResponse?> HandleCore(
        UpdateGovernanceCollaboratorCommand command,
        IHumanResourcesContext context,
        ICollaboratorAccessBridge accessBridge,
        CancellationToken cancellationToken)
    {
        var collaborator = await context.Collaborators
            .FirstOrDefaultAsync(c => c.Id == command.CollaboratorId, cancellationToken);

        if (collaborator is null)
            return null;

        collaborator.CorrectProfile(
            firstName: string.IsNullOrWhiteSpace(command.FirstName) ? collaborator.FirstName : command.FirstName,
            lastName: command.LastName ?? collaborator.LastName,
            description: string.IsNullOrWhiteSpace(command.Description) ? collaborator.Description : command.Description,
            age: command.Age ?? collaborator.Age,
            email: string.IsNullOrWhiteSpace(command.Email) ? collaborator.Email : command.Email,
            phone: string.IsNullOrWhiteSpace(command.Phone) ? collaborator.Phone : command.Phone);

        await context.SaveChangesAsync(cancellationToken);

        var deletedIds = await accessBridge.GetDeletedCollaboratorIdsAsync(cancellationToken);
        var deleted = deletedIds.Contains(collaborator.Id);
        return new SearchCollaboratorsQueryResponse
        {
            Id = collaborator.Id,
            FullName = string.IsNullOrWhiteSpace(collaborator.LastName)
                ? collaborator.FirstName
                : $"{collaborator.FirstName} {collaborator.LastName}",
            Description = collaborator.Description,
            Email = collaborator.Email,
            Age = collaborator.Age,
            Phone = collaborator.Phone,
            Deleted = deleted
        };
    }
}
