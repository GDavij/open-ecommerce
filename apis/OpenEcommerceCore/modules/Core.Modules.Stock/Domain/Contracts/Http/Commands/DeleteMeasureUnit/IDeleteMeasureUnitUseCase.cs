using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteMeasureUnit;

public interface IDeleteMeasureUnitUseCase
{
    Task Handle(DeleteMeasureUnitCommand request, CancellationToken cancellationToken);
}