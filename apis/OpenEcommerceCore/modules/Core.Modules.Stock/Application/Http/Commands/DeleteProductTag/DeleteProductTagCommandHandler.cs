using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Tags;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProductTag;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.DeleteProductTag;

internal class DeleteProductTagCommandHandler : IDeleteProductTagCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    
    public DeleteProductTagCommandHandler(IStockContext dbContext, IMessageBus bus)
    {
        _dbContext = dbContext;
        _bus = bus;
    }

    public async Task Handle(DeleteProductTagCommand request, CancellationToken cancellationToken)
    {
        var existentProductTag = await _dbContext.ProductTags
            .FirstOrDefaultAsync(pt => pt.Id == request.Id, cancellationToken);

        if (existentProductTag is null)
        {
            throw new InvalidProductTagException(request.Id);
        }

        _dbContext.ProductTags.Remove(existentProductTag);

        await _dbContext.SaveChangesAsync(cancellationToken);

        //TODO: Add Retry with Polly
        await _bus.PublishAsync(ProductTagDeletedIntegrationEvent.CreateEvent(request.Id));
    }
}