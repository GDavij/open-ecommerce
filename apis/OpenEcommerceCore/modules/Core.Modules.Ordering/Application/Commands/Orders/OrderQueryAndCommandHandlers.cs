using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Infrastructure.Persistence;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;
using Core.Modules.Ordering.Domain.Entities;
using Core.Modules.Ordering.Domain.Exceptions;
using Core.Modules.Shared.Messaging.Commands.Stock;
using Core.Modules.Shared.Messaging.IntegrationEvents.Ordering.Events;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Ordering.Application.Commands.Orders;

public class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().WithMessage("OrderId is required.");
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required.");
    }
}

public class GetCustomerOrdersQueryValidator : AbstractValidator<GetCustomerOrdersQuery>
{
    public GetCustomerOrdersQueryValidator()
    {
        When(x => x.CustomerId.HasValue, () =>
        {
            RuleFor(x => x.CustomerId!.Value).NotEmpty().WithMessage("CustomerId cannot be empty Guid when specified.");
        });
    }
}

public class GetOrderByIdQueryValidator : AbstractValidator<GetOrderByIdQuery>
{
    public GetOrderByIdQueryValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().WithMessage("OrderId is required.");
    }
}

internal class OrderQueryAndCommandHandlers :
    IGetCustomerOrdersQueryHandler,
    IGetOrderByIdQueryHandler,
    ICancelOrderCommandHandler
{
    private readonly IOrderingContext _context;
    private readonly IMessageBus _bus;

    public OrderQueryAndCommandHandlers(IOrderingContext context, IMessageBus bus)
    {
        _context = context;
        _bus = bus;
    }

    private static OrderResponse MapOrder(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            Status = order.Status.ToString(),
            PaymentStatus = order.PaymentStatus.ToString(),
            FulfillmentStatus = order.FulfillmentStatus.ToString(),
            TotalAmount = order.TotalAmount,
            ShippingAddress = $"{order.ShippingStreet}, {order.ShippingNeighbourhood}, {order.ShippingState} {order.ShippingZipCode}",
            CreatedAt = order.CreatedAt,
            Items = order.Items.Select(i => new OrderItemResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                TotalPrice = i.TotalPrice
            }).ToList()
        };
    }

    public async Task<List<OrderResponse>> Handle(GetCustomerOrdersQuery request, CancellationToken cancellationToken)
    {
        var queryable = _context.Orders
            .Include(o => o.Items)
            .AsQueryable();

        if (request.CustomerId.HasValue && request.CustomerId.Value != Guid.Empty)
        {
            queryable = queryable.Where(o => o.CustomerId == request.CustomerId.Value);
        }

        var orders = await queryable
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

        return orders.Select(MapOrder).ToList();
    }

    public async Task<OrderResponse> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
        {
            throw new OrderNotFoundException(request.OrderId);
        }

        return MapOrder(order);
    }

    public async Task<OrderResponse> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId && o.CustomerId == request.CustomerId, cancellationToken);

        if (order is null)
        {
            throw new OrderNotFoundException(request.OrderId);
        }

        order.Cancel(request.Reason, System.DateTime.UtcNow);
        await _context.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(new OrderCancelledIntegrationEvent(order.Id, order.CustomerId, request.Reason, System.DateTime.UtcNow));

        return MapOrder(order);
    }
}
