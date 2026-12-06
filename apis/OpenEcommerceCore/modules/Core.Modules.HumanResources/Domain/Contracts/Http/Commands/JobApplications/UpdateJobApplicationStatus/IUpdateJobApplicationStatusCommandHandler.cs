
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.JobApplications.UpdateJobApplicationStatus;

internal interface IUpdateJobApplicationStatusCommandHandler
{
    Task<UpdateJobApplicationStatusCommandResponse> Handle(UpdateJobApplicationStatusCommand request, CancellationToken cancellationToken);
}
