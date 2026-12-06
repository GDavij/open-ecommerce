using System;

namespace Core.Modules.Shared.Messaging.Commands.Stock;

public record ReleaseStockReservationIntegrationCommand(
    Guid ReservationId,
    Guid ProductId,
    int Quantity,
    string? Reason = null);

public record ReleaseStockReservationIntegrationResponse(
    bool Success,
    Guid ReservationId,
    Guid ProductId,
    int QuantityReleased,
    string? ErrorMessage = null);
