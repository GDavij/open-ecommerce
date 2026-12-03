using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateBrand;

public interface ICreateBrandCommandHandler
{
    Task<CreateBrandCommandResponse> Handle(CreateBrandCommand request, CancellationToken cancellationToken);
}