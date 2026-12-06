
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.RemoveWorkHourFromContributionYear;

internal interface IRemoveWorkHourFromContributionYearCommandHandler
{
    Task Handle(RemoveWorkHourFromContributionYearCommand request, CancellationToken cancellationToken);
}
