using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.MeasureUnit;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateMeasureUnit;
using Core.Modules.Stock.Domain.Mappings;
using Core.Modules.Stock.Domain.Entities;
using Core.Modules.Stock.Domain.Exceptions.MeasureUnit;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.CreateMeasureUnit;

internal class CreateMeasureUnitCommandHandler : ICreateMeasureUnitCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IAppConfigService _configService;

    public CreateMeasureUnitCommandHandler(
        IStockContext dbContext,
        IMessageBus bus,
        IAppConfigService configService)
    {
        _dbContext = dbContext;
        _bus = bus;
        _configService = configService;
    }
    
    public async Task<CreateMeasureUnitCommandResponse> Handle(CreateMeasureUnitCommand request, CancellationToken cancellationToken)
    {
        var existentMeasureUnit = await _dbContext.MeasureUnits
            .FirstOrDefaultAsync(m => 
                m.Name == request.Name ||
                m.ShortName == request.ShortName,
                cancellationToken);

        if (existentMeasureUnit is not null)
        {
            throw new AlreadyExistentMeasureUnitException(existentMeasureUnit.Name, existentMeasureUnit.ShortName);
        }

        MeasureUnit measureUnit = MeasureUnit.Create(request.Name, request.ShortName, request.Symbol);
        _dbContext.MeasureUnits.Add(measureUnit);

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        //TODO: Implement Retry With Polly
        await _bus.PublishAsync(MeasureUnitCreatedIntegrationEvent.CreateEvent(measureUnit.MapToMeasureUnitItem()));

        return CreateMeasureUnitCommandResponse.Respond($"measureUnits/{measureUnit.Id}", _configService);
    }
}