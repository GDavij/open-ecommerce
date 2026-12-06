namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;

public record StockDecrementedIntegrationEvent(
    Guid? ReservationId,
    Guid ProductId,
    int Quantity,
    Guid OrderId,
    DateTime TimestampUtc);
