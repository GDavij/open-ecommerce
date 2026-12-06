
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Queries.JobApplications.SearchJobApplications;

internal interface ISearchJobApplicationsQueryHandler
{
    Task<List<SearchJobApplicationsQueryResponse>> Handle(SearchJobApplicationsQuery request, CancellationToken cancellationToken);
}
