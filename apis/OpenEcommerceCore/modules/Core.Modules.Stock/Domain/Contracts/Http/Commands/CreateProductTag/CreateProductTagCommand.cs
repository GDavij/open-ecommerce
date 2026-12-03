
namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateProductTag;

public record CreateProductTagCommand 
{
    public string Name { get; init; }
}