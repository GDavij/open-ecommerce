
namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.GetProduct;

public record GetProductQuery 
{
    public Guid Id { get; init; }
}