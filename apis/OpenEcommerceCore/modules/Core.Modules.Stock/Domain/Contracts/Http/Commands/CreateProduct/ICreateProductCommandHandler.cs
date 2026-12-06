using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateProduct;

public interface ICreateProductCommandHandler
{
    Task<CreateProductCommandResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken);
}