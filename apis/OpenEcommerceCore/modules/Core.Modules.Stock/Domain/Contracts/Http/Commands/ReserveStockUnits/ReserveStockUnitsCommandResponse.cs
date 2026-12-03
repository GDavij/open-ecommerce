namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.ReserveStockUnits;

public record ReserveStockUnitsCommandResponse
{
    public Guid ReservationId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public int RemainingAvailableStock { get; init; }
    public DateTime ExpiresAtUtc { get; init; }
}
