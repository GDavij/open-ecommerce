using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateBrand;

public interface IUpdateBrandCommandHandler
{
    Task<UpdateBrandCommandResponse> Handle(UpdateBrandCommand request, CancellationToken cancellationToken);
}