using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DecrementStockUnits;
using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Stock.Application.Http.Commands.DecrementStockUnits;

internal class DecrementStockUnitsCommandHandler : IDecrementStockUnitsCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IStockDateTimeProvider _dateTimeProvider;

    public DecrementStockUnitsCommandHandler(
        IStockContext dbContext,
        IMessageBus bus,
        IStockDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _bus = bus;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<DecrementStockUnitsCommandResponse> Handle(DecrementStockUnitsCommand request, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product is null)
        {
            throw new InvalidProductException($"Product with ID '{request.ProductId}' was not found.");
        }

        product.DecrementStock(request.Quantity, _dateTimeProvider);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(new StockDecrementedIntegrationEvent(
            request.ReservationId,
            product.Id,
            request.Quantity,
            request.OrderId,
            _dateTimeProvider.UtcNow));

        return new DecrementStockUnitsCommandResponse
        {
            ProductId = product.Id,
            QuantityDecremented = request.Quantity,
            RemainingStockUnitCount = product.StockUnitCount,
            DecrementedAtUtc = _dateTimeProvider.UtcNow
        };
    }
}
