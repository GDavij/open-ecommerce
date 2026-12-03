using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Helpers;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Collaborators;

namespace Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Collaborators;

public interface IGetCollaboratorIsAdminQueryHandler
{
    Task<EvaluationResult<ValueTypeWrapper<bool>>> Handle(GetCollaboratorIsAdminQuery message, CancellationToken cancellationToken = default);
}
