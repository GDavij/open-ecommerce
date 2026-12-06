using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.ReserveStockUnits;

public interface IReserveStockUnitsCommandHandler
{
    Task<ReserveStockUnitsCommandResponse> Handle(ReserveStockUnitsCommand request, CancellationToken cancellationToken);
}
