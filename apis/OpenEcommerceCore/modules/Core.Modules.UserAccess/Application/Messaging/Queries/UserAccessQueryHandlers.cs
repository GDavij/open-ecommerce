using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Helpers;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Administrators;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Collaborators;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Administrators;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Collaborators;

namespace Core.Modules.UserAccess.Application.Messaging.Queries;

/// <summary>
/// Public Wolverine entrypoints delegating cross-module UserAccess queries to internal handlers.
/// </summary>
public sealed class UserAccessQueryHandlers
{
    public Task<EvaluationResult<HashSet<Guid>>> Handle(
        GetAdministratorsIdsQuery message,
        IGetAdministratorsIdsQueryHandler handler,
        CancellationToken cancellationToken) =>
        handler.Handle(message, cancellationToken);

    public Task<EvaluationResult<ValueTypeWrapper<bool>>> Handle(
        GetCollaboratorIsAdminQuery message,
        IGetCollaboratorIsAdminQueryHandler handler,
        CancellationToken cancellationToken) =>
        handler.Handle(message, cancellationToken);

    public Task<EvaluationResult<ValueTypeWrapper<bool>>> Handle(
        GetCollaboratorIsDeletedQuery message,
        IGetCollaboratorIsDeletedQueryHandler handler,
        CancellationToken cancellationToken) =>
        handler.Handle(message, cancellationToken);

    public Task<EvaluationResult<HashSet<Guid>>> Handle(
        GetCollaboratorsIdsFromSectorQuery message,
        IGetCollaboratorsIdsFromSectorQueryHandler handler,
        CancellationToken cancellationToken) =>
        handler.Handle(message, cancellationToken);

    public Task<EvaluationResult<HashSet<Guid>>> Handle(
        GetDeletedCollaboratorsIdsCommandQuery message,
        IGetDeletedCollaboratorsIdsQueryHandler handler,
        CancellationToken cancellationToken) =>
        handler.Handle(message, cancellationToken);
}
