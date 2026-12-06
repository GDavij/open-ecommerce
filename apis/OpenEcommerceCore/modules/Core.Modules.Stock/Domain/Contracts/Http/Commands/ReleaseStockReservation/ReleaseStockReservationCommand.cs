namespace Core.Modules.Stock.Domain.Contracts.Http.Commands.ReleaseStockReservation;

public record ReleaseStockReservationCommand
{
    public Guid ReservationId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public string? Reason { get; init; }
}
