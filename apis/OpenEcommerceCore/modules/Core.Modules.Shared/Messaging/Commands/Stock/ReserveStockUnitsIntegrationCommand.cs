using System;

namespace Core.Modules.Shared.Messaging.Commands.Stock;

public record ReserveStockUnitsIntegrationCommand(
    Guid ProductId,
    int Quantity,
    TimeSpan? ExpirationTimeSpan = null);

public record ReserveStockUnitsIntegrationResponse(
    bool Success,
    Guid ReservationId,
    Guid ProductId,
    int Quantity,
    int RemainingAvailableStock,
    DateTime ExpiresAtUtc,
    string? ErrorMessage = null);
