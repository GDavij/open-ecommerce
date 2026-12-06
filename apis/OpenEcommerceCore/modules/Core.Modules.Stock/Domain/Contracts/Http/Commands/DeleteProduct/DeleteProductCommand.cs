
namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProduct;

public record DeleteProductCommand 
{
    public Guid Id { get; init; }
};