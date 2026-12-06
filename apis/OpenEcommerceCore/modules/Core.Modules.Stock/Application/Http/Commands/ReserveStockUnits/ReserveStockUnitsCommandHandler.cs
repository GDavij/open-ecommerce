using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReserveStockUnits;
using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Stock.Application.Http.Commands.ReserveStockUnits;

internal class ReserveStockUnitsCommandHandler : IReserveStockUnitsCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IStockDateTimeProvider _dateTimeProvider;

    public ReserveStockUnitsCommandHandler(
        IStockContext dbContext,
        IMessageBus bus,
        IStockDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _bus = bus;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<ReserveStockUnitsCommandResponse> Handle(ReserveStockUnitsCommand request, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product is null)
        {
            throw new InvalidProductException($"Product with ID '{request.ProductId}' was not found.");
        }

        product.ReserveStock(request.Quantity, _dateTimeProvider);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var reservationId = Guid.NewGuid();
        var ttl = request.ExpirationTimeSpan ?? TimeSpan.FromMinutes(15);
        var expiresAtUtc = _dateTimeProvider.UtcNow.Add(ttl);

        await _bus.PublishAsync(new StockReservedIntegrationEvent(
            reservationId,
            product.Id,
            request.Quantity,
            expiresAtUtc,
            _dateTimeProvider.UtcNow));

        return new ReserveStockUnitsCommandResponse
        {
            ReservationId = reservationId,
            ProductId = product.Id,
            Quantity = request.Quantity,
            RemainingAvailableStock = product.AvailableStockUnitCount,
            ExpiresAtUtc = expiresAtUtc
        };
    }
}
