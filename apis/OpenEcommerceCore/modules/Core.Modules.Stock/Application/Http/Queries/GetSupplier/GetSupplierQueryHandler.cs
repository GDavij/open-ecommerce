using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetSupplier;
using Core.Modules.Stock.Domain.Exceptions.Supplier;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Queries.GetSupplier;

internal class GetSupplierQueryHandler : IGetSupplierQueryHandler
{
    private readonly IStockContext _dbContext;

    public GetSupplierQueryHandler(IStockContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetSupplierQueryResponse> Handle(GetSupplierQuery request, CancellationToken cancellationToken)
    {
        var supplier = await _dbContext.Suppliers
            .Include(s => s.Address)
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (supplier is null)
        {
            throw new InvalidSupplierException(request.Id);
        }

        return new GetSupplierQueryResponse
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Email = supplier.Email,
            Phone = supplier.Phone,
            State = supplier.Address?.State ?? string.Empty,
            ZipCode = supplier.Address?.ZipCode ?? 0,
            Neighbourhood = supplier.Address?.Neighbourhood ?? string.Empty,
            Street = supplier.Address?.Street ?? string.Empty,
            SalesNumber = supplier.SalesNumber,
            ProductIds = supplier.Products.Select(p => p.Id).ToList()
        };
    }
}
