
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Contracts.GetContract;

internal interface IGetContractQueryHandler
{
    Task<GetContractQueryResponse> Handle(GetContractQuery request, CancellationToken cancellationToken);
}
