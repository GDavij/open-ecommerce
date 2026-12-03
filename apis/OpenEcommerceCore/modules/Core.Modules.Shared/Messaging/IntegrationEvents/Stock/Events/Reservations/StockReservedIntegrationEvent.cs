namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;

public record StockReservedIntegrationEvent(
    Guid ReservationId,
    Guid ProductId,
    int Quantity,
    DateTime ExpiresAtUtc,
    DateTime TimestampUtc);
