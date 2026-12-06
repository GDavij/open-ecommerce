namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;

public record StockReservationReleasedIntegrationEvent(
    Guid ReservationId,
    Guid ProductId,
    int Quantity,
    string Reason,
    DateTime TimestampUtc);
