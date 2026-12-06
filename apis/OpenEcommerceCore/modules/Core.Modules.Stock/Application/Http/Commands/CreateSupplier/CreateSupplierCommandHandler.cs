using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Suppliers;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateSupplier;
using Core.Modules.Stock.Domain.Entities;
using Core.Modules.Stock.Domain.Exceptions.Supplier;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Stock.Application.Http.Commands.CreateSupplier;

internal class CreateSupplierCommandHandler : ICreateSupplierCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IAppConfigService _configService;

    public CreateSupplierCommandHandler(
        IStockContext dbContext,
        IMessageBus bus,
        IAppConfigService configService)
    {
        _dbContext = dbContext;
        _bus = bus;
        _configService = configService;
    }

    public async Task<CreateSupplierCommandResponse> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var existentSupplier = await _dbContext.Suppliers
            .FirstOrDefaultAsync(s => s.Name == request.Name || s.Email == request.Email, cancellationToken);

        if (existentSupplier is not null)
        {
            throw new AlreadyExistentSupplierException(request.Name);
        }

        var address = Address.Create(
            request.State,
            request.ZipCode,
            request.Neighbourhood,
            request.Street);

        var supplier = Supplier.Create(
            Guid.NewGuid(),
            request.Name,
            request.Email,
            request.Phone ?? string.Empty,
            address,
            salesNumber: 0);

        _dbContext.Suppliers.Add(supplier);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(SupplierCreatedIntegrationEvent.CreateEvent(
            supplier.Id,
            supplier.Name,
            supplier.Email,
            supplier.Phone));

        return CreateSupplierCommandResponse.Respond(
            supplier.Id,
            $"api/stock/v1/suppliers/{supplier.Id}",
            _configService);
    }
}
