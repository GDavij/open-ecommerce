namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.DecrementStockUnits;

public record DecrementStockUnitsCommand
{
    public Guid? ReservationId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public Guid OrderId { get; init; }
}
