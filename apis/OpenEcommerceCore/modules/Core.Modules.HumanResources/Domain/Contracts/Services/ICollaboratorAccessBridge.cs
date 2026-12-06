using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.BusinessHierarchy;

namespace Core.Modules.HumanResources.Domain.Contracts.Services;

public interface ICollaboratorAccessBridge
{
    Task<bool> IsAdminAsync(Guid collaboratorId, CancellationToken cancellationToken = default);
    Task<bool> IsDeletedAsync(Guid collaboratorId, CancellationToken cancellationToken = default);
    Task<HashSet<Guid>> GetDeletedCollaboratorIdsAsync(CancellationToken cancellationToken = default);
    Task<HashSet<Guid>> GetAdministratorIdsAsync(CancellationToken cancellationToken = default);
    Task<HashSet<Guid>> GetCollaboratorIdsFromSectorAsync(ECollaboratorSector sector, CancellationToken cancellationToken = default);
}
