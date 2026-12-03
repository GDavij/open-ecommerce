using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateProduct;

public interface IUpdateProductCommandHandler
{
    Task<UpdateProductCommandResponse> Handle(UpdateProductCommand request, CancellationToken cancellationToken);
}