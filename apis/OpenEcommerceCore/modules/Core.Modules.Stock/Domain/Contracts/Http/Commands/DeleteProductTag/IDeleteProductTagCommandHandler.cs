using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProductTag;

internal interface IDeleteProductTagCommandHandler
{
    Task Handle(DeleteProductTagCommand request, CancellationToken cancellationToken);
}