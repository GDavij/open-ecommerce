namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.ReserveStockUnits;

public record ReserveStockUnitsCommand
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public TimeSpan? ExpirationTimeSpan { get; init; }
}
