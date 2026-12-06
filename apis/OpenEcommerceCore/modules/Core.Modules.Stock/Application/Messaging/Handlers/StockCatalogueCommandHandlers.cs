using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateProduct;

namespace Core.Modules.Stock.Application.Messaging.Handlers;

public sealed class StockCatalogueCommandHandlers
{
    public static Task<CreateBrandCommandResponse> Handle(
        CreateBrandCommand command,
        ICreateBrandCommandHandler handler,
        CancellationToken cancellationToken) => handler.Handle(command, cancellationToken);

    public static Task<CreateProductCommandResponse> Handle(
        CreateProductCommand command,
        ICreateProductCommandHandler handler,
        CancellationToken cancellationToken) => handler.Handle(command, cancellationToken);
}
