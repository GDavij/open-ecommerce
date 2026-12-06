
namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.RemoveImageFromProduct;

public record RemoveImageFromProductCommand 
{
    public Guid Id { get; init; }
}