using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteSupplier;

public interface IDeleteSupplierCommandHandler
{
    Task Handle(DeleteSupplierCommand request, CancellationToken cancellationToken);
}
