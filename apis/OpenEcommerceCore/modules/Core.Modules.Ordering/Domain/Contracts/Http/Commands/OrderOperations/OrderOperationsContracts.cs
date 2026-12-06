using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;

namespace Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;

public record CheckoutOrderCommand
{
    public Guid CustomerId { get; init; }
    public string ShippingStreet { get; init; } = default!;
    public string ShippingNeighbourhood { get; init; } = default!;
    public string ShippingState { get; init; } = default!;
    public string ShippingCity { get; init; } = "São Paulo";
    public int ShippingZipCode { get; init; }
    public string PaymentMethod { get; init; } = "CreditCard";
}

public interface ICheckoutOrderCommandHandler
{
    Task<CheckoutOrderResponse> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken);
}

public record CancelOrderCommand
{
    public Guid OrderId { get; init; }
    public Guid CustomerId { get; init; }
    public string Reason { get; init; } = "Customer requested cancellation";
}

public interface ICancelOrderCommandHandler
{
    Task<OrderResponse> Handle(CancelOrderCommand request, CancellationToken cancellationToken);
}

public record GetCustomerOrdersQuery
{
    public Guid? CustomerId { get; init; }
}

public interface IGetCustomerOrdersQueryHandler
{
    Task<List<OrderResponse>> Handle(GetCustomerOrdersQuery request, CancellationToken cancellationToken);
}

public record GetOrderByIdQuery
{
    public Guid OrderId { get; init; }
}

public interface IGetOrderByIdQueryHandler
{
    Task<OrderResponse> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken);
}
