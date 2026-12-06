
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.AddContracts;

internal interface IAddContractsCommandHandler
{
    Task<AddContractsCommandResponse> Handle(AddContractsCommand request, CancellationToken cancellationToken);
}
