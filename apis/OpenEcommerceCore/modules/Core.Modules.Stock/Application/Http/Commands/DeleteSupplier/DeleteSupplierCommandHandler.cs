using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Suppliers;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteSupplier;
using Core.Modules.Stock.Domain.Exceptions.Supplier;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Stock.Application.Http.Commands.DeleteSupplier;

internal class DeleteSupplierCommandHandler : IDeleteSupplierCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;

    public DeleteSupplierCommandHandler(IStockContext dbContext, IMessageBus bus)
    {
        _dbContext = dbContext;
        _bus = bus;
    }

    public async Task Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await _dbContext.Suppliers
            .Include(s => s.Address)
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (supplier is null)
        {
            throw new InvalidSupplierException(request.Id);
        }

        _dbContext.Addresses.Remove(supplier.Address);
        _dbContext.Suppliers.Remove(supplier);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(SupplierDeletedIntegrationEvent.CreateEvent(supplier.Id));
    }
}
