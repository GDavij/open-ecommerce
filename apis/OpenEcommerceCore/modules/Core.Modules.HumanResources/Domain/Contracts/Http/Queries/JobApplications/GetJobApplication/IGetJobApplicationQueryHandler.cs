
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Queries.JobApplications.GetJobApplication;

internal interface IGetJobApplicationQueryHandler
{
    Task<GetJobApplicationQueryResponse> Handle(GetJobApplicationQuery request, CancellationToken cancellationToken);
}
