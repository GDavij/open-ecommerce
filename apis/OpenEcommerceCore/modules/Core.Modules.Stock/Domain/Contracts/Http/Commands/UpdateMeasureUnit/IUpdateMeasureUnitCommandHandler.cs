using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateMeasureUnit;

public interface IUpdateMeasureUnitCommandHandler
{
    Task<UpdateMeasureUnitCommandResponse> Handle(UpdateMeasureUnitCommand request, CancellationToken cancellationToken);
}