using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.AddImageToProduct;

public interface IAddImageToProductCommandHandler
{
    Task<AddImageToProductCommandResponse> Handle(AddImageToProductCommand request, CancellationToken cancellationToken);
}