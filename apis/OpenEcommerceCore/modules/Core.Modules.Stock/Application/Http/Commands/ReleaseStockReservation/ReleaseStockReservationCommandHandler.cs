using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReleaseStockReservation;
using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Stock.Application.Http.Commands.ReleaseStockReservation;

internal class ReleaseStockReservationCommandHandler : IReleaseStockReservationCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IStockDateTimeProvider _dateTimeProvider;

    public ReleaseStockReservationCommandHandler(
        IStockContext dbContext,
        IMessageBus bus,
        IStockDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _bus = bus;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<ReleaseStockReservationCommandResponse> Handle(ReleaseStockReservationCommand request, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);

        if (product is null)
        {
            throw new InvalidProductException($"Product with ID '{request.ProductId}' was not found.");
        }

        product.ReleaseStock(request.Quantity, _dateTimeProvider);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(new StockReservationReleasedIntegrationEvent(
            request.ReservationId,
            product.Id,
            request.Quantity,
            request.Reason ?? "Manual or timeout release",
            _dateTimeProvider.UtcNow));

        return new ReleaseStockReservationCommandResponse
        {
            ReservationId = request.ReservationId,
            ProductId = product.Id,
            QuantityReleased = request.Quantity,
            CurrentAvailableStock = product.AvailableStockUnitCount,
            ReleasedAtUtc = _dateTimeProvider.UtcNow
        };
    }
}
