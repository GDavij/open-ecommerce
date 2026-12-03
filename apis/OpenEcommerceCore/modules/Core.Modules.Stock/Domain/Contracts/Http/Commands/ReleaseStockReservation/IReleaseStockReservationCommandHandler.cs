using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.ReleaseStockReservation;

public interface IReleaseStockReservationCommandHandler
{
    Task<ReleaseStockReservationCommandResponse> Handle(ReleaseStockReservationCommand request, CancellationToken cancellationToken);
}
