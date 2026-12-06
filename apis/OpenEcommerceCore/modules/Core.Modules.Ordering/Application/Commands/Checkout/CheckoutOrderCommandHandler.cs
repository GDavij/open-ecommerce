using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Infrastructure.Persistence;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;
using Core.Modules.Ordering.Domain.Entities;
using Core.Modules.Shared.Messaging.Commands.Stock;
using Core.Modules.Shared.Messaging.IntegrationEvents.Ordering.Events;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ScenarioControl;
using Wolverine;
using Wolverine.EntityFrameworkCore;

namespace Core.Modules.Ordering.Application.Commands.Checkout;

public class CheckoutOrderCommandValidator : AbstractValidator<CheckoutOrderCommand>
{
    public CheckoutOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required.");
        RuleFor(x => x.ShippingStreet).NotEmpty().WithMessage("ShippingStreet is required.");
        RuleFor(x => x.ShippingNeighbourhood).NotEmpty().WithMessage("ShippingNeighbourhood is required.");
        RuleFor(x => x.ShippingState).NotEmpty().WithMessage("ShippingState is required.");
        RuleFor(x => x.ShippingZipCode).GreaterThan(0).WithMessage("ShippingZipCode must be a positive integer.");
    }
}

internal class CheckoutOrderCommandHandler : ICheckoutOrderCommandHandler
{
    private readonly IOrderingContext _context;
    private readonly IMessageBus _bus;
    private readonly IDbContextOutbox? _outbox;
    private readonly IPaymentAuthorizer _authorizer;
    private readonly IHttpContextAccessor? _httpContext;

    public CheckoutOrderCommandHandler(IOrderingContext context, IMessageBus bus, IHttpContextAccessor? httpContext = null)
        : this(context, bus, outbox: null, authorizer: null, httpContext)
    {
    }

    internal CheckoutOrderCommandHandler(
        IOrderingContext context,
        IMessageBus bus,
        IDbContextOutbox? outbox,
        IPaymentAuthorizer? authorizer = null,
        IHttpContextAccessor? httpContext = null)
    {
        _context = context;
        _bus = bus;
        _outbox = outbox;
        _authorizer = authorizer ?? new LocalPaymentAuthorizer();
        _httpContext = httpContext;
    }

    public async Task<CheckoutOrderResponse> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. Retrieve Customer Cart
        var cart = await _context.ShoppingCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.CustomerId == request.CustomerId, cancellationToken);

        if (cart is null || cart.Items.Count == 0)
        {
            return new CheckoutOrderResponse
            {
                Success = false,
                OrderId = null,
                TotalAmount = 0m,
                Status = "Failed",
                FailureReason = "Shopping cart is empty."
            };
        }

        // 2. Saga Step 1: Reserve Stock for all cart items
        var successfulReservations = new List<(Guid ProductId, Guid ReservationId, int Quantity)>();

        foreach (var item in cart.Items)
        {
            var reserveCmd = new ReserveStockUnitsIntegrationCommand(item.ProductId, item.Quantity, TimeSpan.FromMinutes(15));
            var reserveResponse = await _bus.InvokeAsync<ReserveStockUnitsIntegrationResponse>(reserveCmd, cancellationToken);

            if (!reserveResponse.Success)
            {
                // Compensation: Roll back any previous successful reservations
                foreach (var res in successfulReservations)
                {
                    await _bus.InvokeAsync<ReleaseStockReservationIntegrationResponse>(
                        new ReleaseStockReservationIntegrationCommand(res.ReservationId, res.ProductId, res.Quantity, "Checkout stock reservation compensation"),
                        cancellationToken);
                }

                return new CheckoutOrderResponse
                {
                    Success = false,
                    OrderId = null,
                    TotalAmount = cart.Subtotal,
                    Status = "Failed",
                    FailureReason = $"Stock reservation failed for product '{item.ProductName}': {reserveResponse.ErrorMessage}"
                };
            }

            successfulReservations.Add((item.ProductId, reserveResponse.ReservationId, item.Quantity));
        }

        // 3. Saga Step 2: Payment authorization. The caller cannot skip this check.
        var authorization = _authorizer.Authorize(request);
        if (!authorization.Approved)
        {
            foreach (var res in successfulReservations)
            {
                await _bus.InvokeAsync<ReleaseStockReservationIntegrationResponse>(
                    new ReleaseStockReservationIntegrationCommand(res.ReservationId, res.ProductId, res.Quantity, "Payment authorization declined compensation"),
                    cancellationToken);
            }

            return new CheckoutOrderResponse
            {
                Success = false,
                OrderId = null,
                TotalAmount = cart.Subtotal,
                Status = "PaymentDeclined",
                FailureReason = authorization.Reason
            };
        }

        // 4. Take the reserved units before the order exists. Two databases cannot
        // share one SQL transaction, so the order is persisted only after every
        // decrement succeeds. A failed save restores those units.
        var order = Order.Create(
            customerId: request.CustomerId,
            shippingStreet: request.ShippingStreet,
            shippingNeighbourhood: request.ShippingNeighbourhood,
            shippingState: request.ShippingState,
            shippingZipCode: request.ShippingZipCode,
            reservationId: successfulReservations.FirstOrDefault().ReservationId);

        foreach (var item in cart.Items)
        {
            order.AddItem(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity);
        }

        order.MarkPaid(DateTime.UtcNow);

        var decremented = new List<(Guid ProductId, Guid ReservationId, int Quantity)>();
        foreach (var res in successfulReservations)
        {
            var decrement = await _bus.InvokeAsync<DecrementStockUnitsIntegrationResponse>(
                new DecrementStockUnitsIntegrationCommand(res.ReservationId, res.ProductId, res.Quantity, order.Id),
                cancellationToken);

            if (decrement.Success)
            {
                decremented.Add(res);
                continue;
            }

            await RestoreDecrementedStockAsync(decremented, order.Id, cancellationToken);
            foreach (var pending in successfulReservations)
            {
                if (decremented.Any(done => done.ReservationId == pending.ReservationId))
                    continue;

                await _bus.InvokeAsync<ReleaseStockReservationIntegrationResponse>(
                    new ReleaseStockReservationIntegrationCommand(pending.ReservationId, pending.ProductId, pending.Quantity, "Stock decrement failed before the order was saved"),
                    cancellationToken);
            }

            return new CheckoutOrderResponse
            {
                Success = false,
                OrderId = null,
                TotalAmount = order.TotalAmount,
                Status = "Failed",
                FailureReason = string.IsNullOrWhiteSpace(decrement.ErrorMessage)
                    ? "Stock decrement failed."
                    : decrement.ErrorMessage
            };
        }

        _context.Orders.Add(order);
        cart.Clear();
        var placed = new OrderPlacedIntegrationEvent(order.Id, order.CustomerId, order.TotalAmount, DateTime.UtcNow);
        var paid = new OrderPaidIntegrationEvent(
            order.Id,
            order.CustomerId,
            order.TotalAmount,
            DateTime.UtcNow,
            order.ShippingStreet,
            "S/N",
            null,
            order.ShippingNeighbourhood,
            string.IsNullOrWhiteSpace(request.ShippingCity) ? "São Paulo" : request.ShippingCity.Trim(),
            order.ShippingState,
            order.ShippingZipCode.ToString("D8"),
            LogisticsFlag());
        try
        {
            await PublishAndSaveAsync(_context, _bus, _outbox, placed, paid, cancellationToken);
        }
        catch
        {
            await RestoreDecrementedStockAsync(decremented, order.Id, cancellationToken);
            throw;
        }

        return new CheckoutOrderResponse
        {
            Success = true,
            OrderId = order.Id,
            TotalAmount = order.TotalAmount,
            Status = "Paid",
            FailureReason = null
        };
    }

    private async Task RestoreDecrementedStockAsync(
        List<(Guid ProductId, Guid ReservationId, int Quantity)> decremented,
        Guid orderId,
        CancellationToken cancellationToken)
    {
        foreach (var done in decremented)
        {
            await _bus.InvokeAsync<RestoreStockUnitsIntegrationResponse>(
                new RestoreStockUnitsIntegrationCommand(done.ProductId, done.Quantity, orderId),
                cancellationToken);
        }
    }

    internal static async Task PublishAndSaveAsync(
        IOrderingContext context,
        IMessageBus bus,
        IDbContextOutbox? outbox,
        OrderPlacedIntegrationEvent placed,
        OrderPaidIntegrationEvent paid,
        CancellationToken cancellationToken)
    {
        if (outbox is not null && context is DbContext db)
        {
            outbox.Enroll(db);
            await bus.PublishAsync(placed);
            await bus.PublishAsync(paid);
            await outbox.SaveChangesAndFlushMessagesAsync(cancellationToken);
            return;
        }

        await bus.PublishAsync(placed);
        await bus.PublishAsync(paid);
        await context.SaveChangesAsync(cancellationToken);
    }

    private string? LogisticsFlag()
    {
        var header = _httpContext?.HttpContext?.Request.Headers[ScenarioServices.LogisticsHeader].ToString();
        return string.IsNullOrWhiteSpace(header) ? null : header;
    }
}
