
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.AddWorkHourToContributionYear;

internal interface IAddWorkHourToContributionYearCommandHandler
{
    Task<AddWorkHourToContributionYearCommandResponse> Handle(AddWorkHourToContributionYearCommand request, CancellationToken cancellationToken);
}
