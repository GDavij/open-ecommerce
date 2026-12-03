using System;

namespace Core.Modules.Ordering.Domain.Exceptions;

public class OrderNotFoundException : Exception
{
    public OrderNotFoundException(Guid orderId) : base($"Order with ID '{orderId}' was not found.")
    {
    }
}

internal class ShoppingCartNotFoundException : Exception
{
    public ShoppingCartNotFoundException(Guid customerId) : base($"Shopping cart for customer '{customerId}' was not found.")
    {
    }
}

internal class InvalidOrderException : Exception
{
    public InvalidOrderException(string message) : base(message)
    {
    }
}
