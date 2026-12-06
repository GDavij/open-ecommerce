using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.HumanResources.Domain.Contracts.Services;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.Helpers;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Administrators;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Collaborators;
using Wolverine;

namespace Core.Modules.HumanResources.Infrastructure.Services;

internal sealed class CollaboratorAccessBridge : ICollaboratorAccessBridge
{
    private readonly IMessageBus _bus;

    public CollaboratorAccessBridge(IMessageBus bus)
    {
        _bus = bus;
    }

    public async Task<bool> IsAdminAsync(Guid collaboratorId, CancellationToken cancellationToken = default)
    {
        var result = await _bus.InvokeAsync<EvaluationResult<ValueTypeWrapper<bool>>>(
            new GetCollaboratorIsAdminQuery { Id = collaboratorId }, cancellationToken);
        return result.Eval.Value;
    }

    public async Task<bool> IsDeletedAsync(Guid collaboratorId, CancellationToken cancellationToken = default)
    {
        var result = await _bus.InvokeAsync<EvaluationResult<ValueTypeWrapper<bool>>>(
            new GetCollaboratorIsDeletedQuery(collaboratorId), cancellationToken);
        return result.Eval.Value;
    }

    public async Task<HashSet<Guid>> GetDeletedCollaboratorIdsAsync(CancellationToken cancellationToken = default)
    {
        var result = await _bus.InvokeAsync<EvaluationResult<HashSet<Guid>>>(
            new GetDeletedCollaboratorsIdsCommandQuery(), cancellationToken);
        return result.Eval;
    }

    public async Task<HashSet<Guid>> GetAdministratorIdsAsync(CancellationToken cancellationToken = default)
    {
        var result = await _bus.InvokeAsync<EvaluationResult<HashSet<Guid>>>(
            new GetAdministratorsIdsQuery(), cancellationToken);
        return result.Eval;
    }

    public async Task<HashSet<Guid>> GetCollaboratorIdsFromSectorAsync(ECollaboratorSector sector, CancellationToken cancellationToken = default)
    {
        var result = await _bus.InvokeAsync<EvaluationResult<HashSet<Guid>>>(
            new GetCollaboratorsIdsFromSectorQuery(sector), cancellationToken);
        return result.Eval;
    }
}
