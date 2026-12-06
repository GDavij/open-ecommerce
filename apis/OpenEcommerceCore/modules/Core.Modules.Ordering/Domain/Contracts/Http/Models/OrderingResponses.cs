using System;
using System.Collections.Generic;

namespace Core.Modules.Ordering.Domain.Contracts.Http.Models;

public record ShoppingCartItemResponse
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = default!;
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
    public decimal TotalPrice { get; init; }
}

public record ShoppingCartResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public decimal Subtotal { get; init; }
    public List<ShoppingCartItemResponse> Items { get; init; } = new();
}

public record OrderItemResponse
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = default!;
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
    public decimal TotalPrice { get; init; }
}

public record OrderResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string Status { get; init; } = default!;
    public string PaymentStatus { get; init; } = default!;
    public string FulfillmentStatus { get; init; } = default!;
    public decimal TotalAmount { get; init; }
    public string ShippingAddress { get; init; } = default!;
    public DateTime CreatedAt { get; init; }
    public List<OrderItemResponse> Items { get; init; } = new();
}

public record CheckoutOrderResponse
{
    public bool Success { get; init; }
    public Guid? OrderId { get; init; }
    public decimal TotalAmount { get; init; }
    public string Status { get; init; } = default!;
    public string? FailureReason { get; init; }
}
