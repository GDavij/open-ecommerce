using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.MeasureUnit;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateMeasureUnit;
using Core.Modules.Stock.Domain.Mappings;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.UpdateMeasureUnit;

internal class UpdateMeasureUnitCommandHandler : IUpdateMeasureUnitCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IAppConfigService _configService;

    public UpdateMeasureUnitCommandHandler(IStockContext dbContext, IMessageBus bus, IAppConfigService configService)
    {
        _dbContext = dbContext;
        _bus = bus;
        _configService = configService;
    }

    public async Task<UpdateMeasureUnitCommandResponse> Handle(UpdateMeasureUnitCommand request, CancellationToken cancellationToken)
    {
        var existentMeasureUnit = await _dbContext.MeasureUnits
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (existentMeasureUnit is null)
        {
            throw new InvalidMeasureUnitException(request.Id);
        }

        existentMeasureUnit.Name = request.Name;
        existentMeasureUnit.ShortName = request.ShortName;
        existentMeasureUnit.Symbol = request.Symbol;

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        //TODO: Add Retry with Polly
        await _bus.PublishAsync(MeasureUnitUpdatedIntegrationEvent.CreateEvent(existentMeasureUnit.MapToMeasureUnitItem()));
        
        return UpdateMeasureUnitCommandResponse.Respond($"measureUnits/{existentMeasureUnit.Id}", _configService);
    }
}