using System;
using System.Collections.Generic;
using System.Linq;
using Core.Modules.Ordering.Domain.Exceptions;

namespace Core.Modules.Ordering.Domain.Entities;

internal class ShoppingCartItem
{
    public Guid Id { get; init; }
    public Guid ShoppingCartId { get; private set; }
    public ShoppingCart ShoppingCart { get; private set; } = default!;
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = default!;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    public decimal TotalPrice => UnitPrice * Quantity;

    private ShoppingCartItem()
    {
    }

    public static ShoppingCartItem Create(
        Guid shoppingCartId,
        Guid productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOrderException("Item quantity must be greater than zero.");
        if (unitPrice < 0)
            throw new InvalidOrderException("Item unit price cannot be negative.");

        return new ShoppingCartItem
        {
            Id = Guid.NewGuid(),
            ShoppingCartId = shoppingCartId,
            ProductId = productId,
            ProductName = productName.Trim(),
            UnitPrice = unitPrice,
            Quantity = quantity
        };
    }

    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidOrderException("Item quantity must be greater than zero.");

        Quantity = quantity;
    }
}

internal class ShoppingCart
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; private set; }
    public DateTime CreatedAt { get; init; }
    public DateTime LastUpdate { get; private set; }

    public List<ShoppingCartItem> Items { get; private set; } = new();

    public decimal Subtotal => Items.Sum(i => i.TotalPrice);

    private ShoppingCart()
    {
    }

    public static ShoppingCart Create(Guid customerId)
    {
        var now = DateTime.UtcNow;
        return new ShoppingCart
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            CreatedAt = now,
            LastUpdate = now
        };
    }

    public void AddItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        var existing = Items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
        {
            existing.UpdateQuantity(existing.Quantity + quantity);
        }
        else
        {
            Items.Add(ShoppingCartItem.Create(Id, productId, productName, unitPrice, quantity));
        }

        LastUpdate = DateTime.UtcNow;
    }

    public void UpdateItemQuantity(Guid productId, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
        {
            throw new InvalidOrderException($"Product '{productId}' not in cart.");
        }

        if (quantity <= 0)
        {
            Items.Remove(item);
        }
        else
        {
            item.UpdateQuantity(quantity);
        }

        LastUpdate = DateTime.UtcNow;
    }

    public void RemoveItem(Guid productId)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is not null)
        {
            Items.Remove(item);
            LastUpdate = DateTime.UtcNow;
        }
    }

    public void Clear()
    {
        Items.Clear();
        LastUpdate = DateTime.UtcNow;
    }
}
