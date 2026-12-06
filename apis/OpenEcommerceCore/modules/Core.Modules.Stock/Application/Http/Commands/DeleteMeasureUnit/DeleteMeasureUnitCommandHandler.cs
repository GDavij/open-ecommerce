using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.MeasureUnit;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteMeasureUnit;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.DeleteMeasureUnit;

internal class DeleteMeasureUnitCommandHandler : IDeleteMeasureUnitUseCase
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;

    public DeleteMeasureUnitCommandHandler(IStockContext dbContext, IMessageBus bus)
    {
        _dbContext = dbContext;
        _bus = bus;
    }

    public async Task Handle(DeleteMeasureUnitCommand request, CancellationToken cancellationToken)
    {
        var existentMeasureUnit = await _dbContext.MeasureUnits
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (existentMeasureUnit is null)
        {
            throw new InvalidMeasureUnitException(request.Id);
        }

        _dbContext.MeasureUnits.Remove(existentMeasureUnit);

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        //TODO: Add Retry
        await _bus.PublishAsync(MeasureUnitDeletedIntegrationEvent.CreateEvent(request.Id));
    }
}