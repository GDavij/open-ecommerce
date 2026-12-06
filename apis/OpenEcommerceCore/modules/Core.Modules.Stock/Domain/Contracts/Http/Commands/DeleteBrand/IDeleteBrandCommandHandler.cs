using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteBrand;

internal interface IDeleteBrandCommandHandler
{
    Task Handle(DeleteBrandCommand request, CancellationToken cancellationToken);
}