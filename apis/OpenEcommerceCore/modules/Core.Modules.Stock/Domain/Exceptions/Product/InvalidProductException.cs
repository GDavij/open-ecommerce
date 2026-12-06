using System;

namespace Core.Modules.Stock.Domain.Exceptions.Product;

internal class InvalidProductException : Exception
{
    public InvalidProductException(Guid productId) : base($"Invalid Product was sent with Id: {productId}")
    {}

    public InvalidProductException(string message) : base(message)
    {}

    public InvalidProductException(Guid productId, string message) : base($"Product '{productId}': {message}")
    {}
}
