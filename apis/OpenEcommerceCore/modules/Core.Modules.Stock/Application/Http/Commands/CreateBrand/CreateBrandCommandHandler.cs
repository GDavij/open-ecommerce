using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Brand;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateBrand;
using Core.Modules.Stock.Domain.Mappings;
using Core.Modules.Stock.Domain.Entities;
using Core.Modules.Stock.Domain.Exceptions.Brand;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.CreateBrand;

internal class CreateBrandCommandHandler : ICreateBrandCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IAppConfigService _configService;

    public CreateBrandCommandHandler(IStockContext dbContext, IMessageBus bus, IAppConfigService configService)
    {
        _dbContext = dbContext;
        _bus = bus;
        _configService = configService;
    }

    public async Task<CreateBrandCommandResponse> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        var existentBrand = await _dbContext.Brands
            .FirstOrDefaultAsync(b => b.Name == request.Name, cancellationToken);

        if (existentBrand is not null)
        {
            throw new AlreadyExistentBrandException(request.Name);
        }

        var brand = Brand.Create(request.Name, request.Description ?? string.Empty);

        _dbContext.Brands.Add(brand);

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        //TODO: Must add Retry with Polly
        await _bus.PublishAsync(BrandCreatedIntegrationEvent.CreateEvent(brand.MapToBrandItem()));
        
        return CreateBrandCommandResponse.Respond($"brands/{brand.Id}", _configService);
    }
}