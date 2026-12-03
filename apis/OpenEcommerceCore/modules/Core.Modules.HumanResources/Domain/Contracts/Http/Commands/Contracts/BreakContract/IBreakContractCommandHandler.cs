
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.BreakContract;

internal interface IBreakContractCommandHandler
{
    Task Handle(BreakContractCommand request, CancellationToken cancellationToken);
}
