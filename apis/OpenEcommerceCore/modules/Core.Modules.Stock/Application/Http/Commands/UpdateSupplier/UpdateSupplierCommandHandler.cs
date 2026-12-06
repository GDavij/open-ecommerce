using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Suppliers;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateSupplier;
using Core.Modules.Stock.Domain.Exceptions.Supplier;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Stock.Application.Http.Commands.UpdateSupplier;

internal class UpdateSupplierCommandHandler : IUpdateSupplierCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IAppConfigService _configService;

    public UpdateSupplierCommandHandler(
        IStockContext dbContext,
        IMessageBus bus,
        IAppConfigService configService)
    {
        _dbContext = dbContext;
        _bus = bus;
        _configService = configService;
    }

    public async Task<UpdateSupplierCommandResponse> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await _dbContext.Suppliers
            .Include(s => s.Address)
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (supplier is null)
        {
            throw new InvalidSupplierException(request.Id);
        }

        var conflict = await _dbContext.Suppliers
            .AnyAsync(s => s.Id != request.Id && (s.Name == request.Name || s.Email == request.Email), cancellationToken);

        if (conflict)
        {
            throw new AlreadyExistentSupplierException(request.Name);
        }

        supplier.Name = request.Name;
        supplier.Email = request.Email;
        supplier.Phone = request.Phone;

        supplier.Address.State = request.State;
        supplier.Address.ZipCode = request.ZipCode;
        supplier.Address.Neighbourhood = request.Neighbourhood;
        supplier.Address.Street = request.Street;

        await _dbContext.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(SupplierUpdatedIntegrationEvent.CreateEvent(
            supplier.Id,
            supplier.Name,
            supplier.Email,
            supplier.Phone));

        return UpdateSupplierCommandResponse.Respond(
            supplier.Id,
            $"api/stock/v1/suppliers/{supplier.Id}",
            _configService);
    }
}
