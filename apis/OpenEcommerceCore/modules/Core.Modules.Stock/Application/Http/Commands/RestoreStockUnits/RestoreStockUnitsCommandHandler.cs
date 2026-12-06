using Core.Modules.Shared.Messaging.Commands.Stock;
using Core.Modules.Stock.Application.Messaging.Handlers;
using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.RestoreStockUnits;

internal sealed class RestoreStockUnitsCommandHandler : IRestoreStockUnitsCommandHandler
{
    private readonly IStockContext _context;
    private readonly IStockDateTimeProvider _clock;

    public RestoreStockUnitsCommandHandler(IStockContext context, IStockDateTimeProvider clock)
    {
        _context = context;
        _clock = clock;
    }

    public async Task<RestoreStockUnitsIntegrationResponse> Handle(
        RestoreStockUnitsIntegrationCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.Id == command.ProductId, cancellationToken);

        if (product is null)
        {
            return new RestoreStockUnitsIntegrationResponse(
                Success: false,
                ProductId: command.ProductId,
                QuantityRestored: 0,
                ErrorMessage: "Product was not found.");
        }

        product.IncrementStock(command.Quantity, _clock);
        await _context.SaveChangesAsync(cancellationToken);
        return new RestoreStockUnitsIntegrationResponse(
            Success: true,
            ProductId: product.Id,
            QuantityRestored: command.Quantity);
    }
}
