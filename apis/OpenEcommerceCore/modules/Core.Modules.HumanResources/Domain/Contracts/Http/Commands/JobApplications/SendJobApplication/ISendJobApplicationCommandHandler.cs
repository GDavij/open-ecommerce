
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.JobApplications.SendJobApplication;

internal interface ISendJobApplicationCommandHandler
{
    Task Handle(SendJobApplicationCommand request, CancellationToken cancellationToken);
}
