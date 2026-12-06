using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.Commands.Stock;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DecrementStockUnits;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReleaseStockReservation;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReserveStockUnits;
using Core.Modules.Stock.Domain.Exceptions.Product;

namespace Core.Modules.Stock.Application.Messaging.Handlers;

public class StockIntegrationCommandHandlers
{
    public static async Task<ReserveStockUnitsIntegrationResponse> Handle(
        ReserveStockUnitsIntegrationCommand command,
        IReserveStockUnitsCommandHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await handler.Handle(new ReserveStockUnitsCommand
            {
                ProductId = command.ProductId,
                Quantity = command.Quantity,
                ExpirationTimeSpan = command.ExpirationTimeSpan
            }, cancellationToken);

            return new ReserveStockUnitsIntegrationResponse(
                Success: true,
                ReservationId: result.ReservationId,
                ProductId: result.ProductId,
                Quantity: result.Quantity,
                RemainingAvailableStock: result.RemainingAvailableStock,
                ExpiresAtUtc: result.ExpiresAtUtc);
        }
        catch (InvalidProductException ex)
        {
            return new ReserveStockUnitsIntegrationResponse(
                Success: false,
                ReservationId: Guid.Empty,
                ProductId: command.ProductId,
                Quantity: command.Quantity,
                RemainingAvailableStock: 0,
                ExpiresAtUtc: DateTime.UtcNow,
                ErrorMessage: ex.Message);
        }
    }

    public static async Task<ReleaseStockReservationIntegrationResponse> Handle(
        ReleaseStockReservationIntegrationCommand command,
        IReleaseStockReservationCommandHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await handler.Handle(new ReleaseStockReservationCommand
            {
                ReservationId = command.ReservationId,
                ProductId = command.ProductId,
                Quantity = command.Quantity,
                Reason = command.Reason
            }, cancellationToken);

            return new ReleaseStockReservationIntegrationResponse(
                Success: true,
                ReservationId: result.ReservationId,
                ProductId: result.ProductId,
                QuantityReleased: result.QuantityReleased);
        }
        catch (Exception ex)
        {
            return new ReleaseStockReservationIntegrationResponse(
                Success: false,
                ReservationId: command.ReservationId,
                ProductId: command.ProductId,
                QuantityReleased: 0,
                ErrorMessage: ex.Message);
        }
    }

    public static async Task<DecrementStockUnitsIntegrationResponse> Handle(
        DecrementStockUnitsIntegrationCommand command,
        IDecrementStockUnitsCommandHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await handler.Handle(new DecrementStockUnitsCommand
            {
                ReservationId = command.ReservationId,
                ProductId = command.ProductId,
                Quantity = command.Quantity,
                OrderId = command.OrderId
            }, cancellationToken);

            return new DecrementStockUnitsIntegrationResponse(
                Success: true,
                ProductId: result.ProductId,
                QuantityDecremented: result.QuantityDecremented,
                RemainingStockUnitCount: result.RemainingStockUnitCount);
        }
        catch (Exception ex)
        {
            return new DecrementStockUnitsIntegrationResponse(
                Success: false,
                ProductId: command.ProductId,
                QuantityDecremented: 0,
                RemainingStockUnitCount: 0,
                ErrorMessage: ex.Message);
        }
    }

    public static async Task<RestoreStockUnitsIntegrationResponse> Handle(
        RestoreStockUnitsIntegrationCommand command,
        IRestoreStockUnitsCommandHandler handler,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(command, cancellationToken);
    }
}

public interface IRestoreStockUnitsCommandHandler
{
    Task<RestoreStockUnitsIntegrationResponse> Handle(
        RestoreStockUnitsIntegrationCommand command,
        CancellationToken cancellationToken);
}
