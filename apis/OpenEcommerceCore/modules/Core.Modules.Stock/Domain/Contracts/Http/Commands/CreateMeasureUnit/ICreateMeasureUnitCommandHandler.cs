using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateMeasureUnit;

public interface ICreateMeasureUnitCommandHandler
{
    Task<CreateMeasureUnitCommandResponse> Handle(CreateMeasureUnitCommand request, CancellationToken cancellationToken);
}