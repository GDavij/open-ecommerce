using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateProductTag;

public interface ICreateProductTagCommandHandler
{
    Task<CreateProductTagCommandResponse> Handle(CreateProductTagCommand request, CancellationToken cancellationToken);
}