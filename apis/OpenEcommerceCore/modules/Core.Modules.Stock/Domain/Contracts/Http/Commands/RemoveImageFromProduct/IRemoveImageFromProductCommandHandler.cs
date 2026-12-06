using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.RemoveImageFromProduct;

public interface IRemoveImageFromProductCommandHandler
{
    Task<RemoveImageFromProductCommandResponse> Handle(RemoveImageFromProductCommand request, CancellationToken cancellationToken);
}