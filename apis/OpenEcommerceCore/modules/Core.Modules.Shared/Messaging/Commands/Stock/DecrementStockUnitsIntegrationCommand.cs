using System;

namespace Core.Modules.Shared.Messaging.Commands.Stock;

public record DecrementStockUnitsIntegrationCommand(
    Guid? ReservationId,
    Guid ProductId,
    int Quantity,
    Guid OrderId);

public record DecrementStockUnitsIntegrationResponse(
    bool Success,
    Guid ProductId,
    int QuantityDecremented,
    int RemainingStockUnitCount,
    string? ErrorMessage = null);

public record RestoreStockUnitsIntegrationCommand(
    Guid ProductId,
    int Quantity,
    Guid OrderId);

public record RestoreStockUnitsIntegrationResponse(
    bool Success,
    Guid ProductId,
    int QuantityRestored,
    string? ErrorMessage = null);
