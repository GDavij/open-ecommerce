using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProduct;

internal interface IDeleteProductCommandHandler
{
    Task Handle(DeleteProductCommand request, CancellationToken cancellationToken);
}