using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Tags;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateProductTag;
using Core.Modules.Stock.Domain.Mappings;
using Core.Modules.Stock.Domain.Entities.Product;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Core.Modules.Stock.Domain.Exceptions.ProductTag;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.CreateProductTag;

internal class CreateProductTagCommandHandler : ICreateProductTagCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IAppConfigService _configService;

    public CreateProductTagCommandHandler(IStockContext dbContext, IMessageBus bus, IAppConfigService configService)
    {
        _dbContext = dbContext;
        _bus = bus;
        _configService = configService;
    }

    public async Task<CreateProductTagCommandResponse> Handle(CreateProductTagCommand request, CancellationToken cancellationToken)
    {
        var existentProductTag = await _dbContext.ProductTags
            .FirstOrDefaultAsync(pt => pt.Name == request.Name, cancellationToken);

        if (existentProductTag is not null)
        {
            throw new AlreadyExistentProductTagException(request.Name);
        }
        var productTag = ProductTag.Create(request.Name);

        _dbContext.ProductTags.Add(productTag);

        await _dbContext.SaveChangesAsync(cancellationToken);

        //TODO: Add Retry with Polly
        await _bus.PublishAsync(ProductTagCreatedIntegrationEvent.CreateEvent(productTag.MapToProductTagItem()));
        
        return CreateProductTagCommandResponse.Respond($"tags/{productTag.Id}", _configService);
    }
}