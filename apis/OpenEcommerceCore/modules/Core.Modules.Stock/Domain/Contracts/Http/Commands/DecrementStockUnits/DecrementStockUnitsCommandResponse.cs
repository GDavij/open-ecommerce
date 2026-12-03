namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DecrementStockUnits;

public record DecrementStockUnitsCommandResponse
{
    public Guid ProductId { get; init; }
    public int QuantityDecremented { get; init; }
    public int RemainingStockUnitCount { get; init; }
    public DateTime DecrementedAtUtc { get; init; }
}
