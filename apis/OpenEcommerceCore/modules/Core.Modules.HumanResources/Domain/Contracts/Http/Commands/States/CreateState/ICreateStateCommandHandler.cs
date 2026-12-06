
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.States.CreateState;

internal interface ICreateStateCommandHandler
{
    Task<CreateStateCommandResponse> Handle(CreateStateCommand request, CancellationToken cancellationToken);
}
