using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Product;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProduct;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.DeleteProduct;

internal class DeleteProductCommandHandler : IDeleteProductCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;

    public DeleteProductCommandHandler(IStockContext dbContext, IMessageBus bus)
    {
        _dbContext = dbContext;
        _bus = bus;
    }

    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var existentProduct = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (existentProduct is null)
        {
            throw new InvalidProductException(request.Id);
        }

        _dbContext.Products.Remove(existentProduct);

        await _dbContext.SaveChangesAsync(cancellationToken);

        // Add Retry With Polly
        await _bus.PublishAsync(ProductDeletedIntegrationEvent.CreateEvent(request.Id));
    }
}