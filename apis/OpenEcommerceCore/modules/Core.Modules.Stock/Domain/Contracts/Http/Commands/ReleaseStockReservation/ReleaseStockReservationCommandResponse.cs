namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.ReleaseStockReservation;

public record ReleaseStockReservationCommandResponse
{
    public Guid ReservationId { get; init; }
    public Guid ProductId { get; init; }
    public int QuantityReleased { get; init; }
    public int CurrentAvailableStock { get; init; }
    public DateTime ReleasedAtUtc { get; init; }
}
