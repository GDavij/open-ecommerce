
namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteMeasureUnit;

public record DeleteMeasureUnitCommand 
{
    public Guid Id { get; init; }
}