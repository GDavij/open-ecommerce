using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DecrementStockUnits;

public interface IDecrementStockUnitsCommandHandler
{
    Task<DecrementStockUnitsCommandResponse> Handle(DecrementStockUnitsCommand request, CancellationToken cancellationToken);
}
