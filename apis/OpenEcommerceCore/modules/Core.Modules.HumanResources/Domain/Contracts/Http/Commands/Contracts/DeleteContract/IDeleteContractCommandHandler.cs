
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.DeleteContract;

internal interface IDeleteContractCommandHandler
{
    Task Handle(DeleteContractCommand request, CancellationToken cancellationToken);
}
