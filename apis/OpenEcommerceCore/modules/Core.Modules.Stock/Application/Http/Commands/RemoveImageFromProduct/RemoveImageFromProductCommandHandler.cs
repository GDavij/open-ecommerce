using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Product;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.RemoveImageFromProduct;
using Core.Modules.Stock.Domain.Entities.Product;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.RemoveImageFromProduct;

internal class RemoveImageFromProductCommandHandler : IRemoveImageFromProductCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;

    public RemoveImageFromProductCommandHandler(
        IStockContext dbContext,
        IMessageBus bus)
    {
        _dbContext = dbContext;
        _bus = bus;
    }

    public async Task<RemoveImageFromProductCommandResponse> Handle(RemoveImageFromProductCommand request, CancellationToken cancellationToken)
    {
        ProductImage? existentImage = await _dbContext.ProductImages
            .Include(pi => pi.Product)
            .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

        if (existentImage == null)
        {
            throw new ProductImageBadRequestException(request.Id);
        }

        var productId = existentImage.Product.Id;
        var imageId = existentImage.Id;

        _dbContext.ProductImages.Remove(existentImage);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Add Retry with Polly because it can happens data inconsistency
        await _bus.PublishAsync(RemoveImageFromProductIntegrationEvent.CreateEvent(productId, imageId));

        return RemoveImageFromProductCommandResponse.RespondWithSuccess();
    }
}