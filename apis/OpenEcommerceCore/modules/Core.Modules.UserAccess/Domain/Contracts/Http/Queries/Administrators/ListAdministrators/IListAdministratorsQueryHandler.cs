using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Shared.Domain.ResultObjects;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Queries.Administrators.ListAdministrators;

internal interface IListAdministratorsQueryHandler
{
    Task<SearchResult<PaginatedList<ListAdministratorsQueryResponse>>> Handle(ListAdministratorsQuery request, CancellationToken cancellationToken);
}
