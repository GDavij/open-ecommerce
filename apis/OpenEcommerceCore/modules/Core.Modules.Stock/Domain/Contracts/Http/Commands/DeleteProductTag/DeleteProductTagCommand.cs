
namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProductTag;

public record DeleteProductTagCommand 
{
    public Guid Id { get; init; }
}