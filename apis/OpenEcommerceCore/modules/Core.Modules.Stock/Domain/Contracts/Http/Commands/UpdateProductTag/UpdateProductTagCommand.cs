
namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateProductTag;

public record UpdateProductTagCommand 
{
    public Guid Id { get; init; }
    public string Name { get; init; }
}