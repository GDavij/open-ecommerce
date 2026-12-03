using System;
using System.Collections.Generic;
using System.Linq;
using Core.Modules.Ordering.Domain.Enums;
using Core.Modules.Ordering.Domain.Exceptions;

namespace Core.Modules.Ordering.Domain.Entities;

internal class OrderItem
{
    public Guid Id { get; init; }
    public Guid OrderId { get; private set; }
    public Order Order { get; private set; } = default!;
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = default!;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    public decimal TotalPrice => UnitPrice * Quantity;

    private OrderItem()
    {
    }

    public static OrderItem Create(
        Guid orderId,
        Guid productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOrderException("Item quantity must be greater than zero.");
        if (unitPrice < 0)
            throw new InvalidOrderException("Item unit price cannot be negative.");

        return new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            ProductId = productId,
            ProductName = productName.Trim(),
            UnitPrice = unitPrice,
            Quantity = quantity
        };
    }
}

internal class Order
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;
    public PaymentStatus PaymentStatus { get; private set; } = PaymentStatus.Pending;
    public FulfillmentStatus FulfillmentStatus { get; private set; } = FulfillmentStatus.Unfulfilled;
    public decimal TotalAmount { get; private set; }
    public string ShippingStreet { get; private set; } = default!;
    public string ShippingNeighbourhood { get; private set; } = default!;
    public string ShippingState { get; private set; } = default!;
    public int ShippingZipCode { get; private set; }
    public Guid? ReservationId { get; private set; }
    public DateTime CreatedAt { get; init; }
    public DateTime LastUpdate { get; private set; }

    public List<OrderItem> Items { get; private set; } = new();

    private Order()
    {
    }

    public static Order Create(
        Guid customerId,
        string shippingStreet,
        string shippingNeighbourhood,
        string shippingState,
        int shippingZipCode,
        Guid? reservationId = null)
    {
        var now = DateTime.UtcNow;
        return new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Status = OrderStatus.Draft,
            PaymentStatus = PaymentStatus.Pending,
            FulfillmentStatus = FulfillmentStatus.Unfulfilled,
            TotalAmount = 0m,
            ShippingStreet = shippingStreet.Trim(),
            ShippingNeighbourhood = shippingNeighbourhood.Trim(),
            ShippingState = shippingState.Trim().ToUpperInvariant(),
            ShippingZipCode = shippingZipCode,
            ReservationId = reservationId,
            CreatedAt = now,
            LastUpdate = now
        };
    }

    public void AddItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        var item = OrderItem.Create(Id, productId, productName, unitPrice, quantity);
        Items.Add(item);
        TotalAmount = Items.Sum(i => i.TotalPrice);
        LastUpdate = DateTime.UtcNow;
    }

    public void MarkPaid(DateTime atUtc)
    {
        Status = OrderStatus.Paid;
        PaymentStatus = PaymentStatus.Captured;
        FulfillmentStatus = FulfillmentStatus.Processing;
        LastUpdate = atUtc;
    }

    public void Cancel(string reason, DateTime atUtc)
    {
        Status = OrderStatus.Cancelled;
        PaymentStatus = PaymentStatus == PaymentStatus.Captured ? PaymentStatus.Refunded : PaymentStatus.Failed;
        FulfillmentStatus = FulfillmentStatus.Cancelled;
        LastUpdate = atUtc;
    }
}
