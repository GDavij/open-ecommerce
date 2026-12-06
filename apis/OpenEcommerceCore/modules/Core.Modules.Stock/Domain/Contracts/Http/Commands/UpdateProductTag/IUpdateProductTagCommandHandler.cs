using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateProductTag;

internal interface IUpdateProductTagCommandHandler
{
    Task<UpdateProductTagCommandResponse> Handle(UpdateProductTagCommand request, CancellationToken cancellationToken);
}