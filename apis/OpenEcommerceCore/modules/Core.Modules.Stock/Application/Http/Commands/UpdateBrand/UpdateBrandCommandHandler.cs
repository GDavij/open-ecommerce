using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Brand;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateBrand;
using Core.Modules.Stock.Domain.Mappings;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.UpdateBrand;

internal class UpdateBrandCommandHandler : IUpdateBrandCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IAppConfigService _configService;

    public UpdateBrandCommandHandler(IStockContext dbContext, IMessageBus bus, IAppConfigService configService)
    {
        _dbContext = dbContext;
        _bus = bus;
        _configService = configService;
    }

    public async Task<UpdateBrandCommandResponse> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        var existentBrand = await _dbContext.Brands
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        if (existentBrand is null)
        {
            throw new InvalidBrandException(request.Id);
        }

        existentBrand.Name = request.Name;
        existentBrand.Description = request.Description;

        await _dbContext.SaveChangesAsync(cancellationToken);

        //TODO: Add Retry with Polly
        await _bus.PublishAsync(BrandUpdatedIntegrationEvent.CreateEvent(existentBrand.MapToBrandItem()));

        return UpdateBrandCommandResponse.Respond($"brands/{existentBrand.Id}", _configService);
    }
}