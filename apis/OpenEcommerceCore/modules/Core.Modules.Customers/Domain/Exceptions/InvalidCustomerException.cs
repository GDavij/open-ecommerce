using System;

namespace Core.Modules.Customers.Domain.Exceptions;

internal class InvalidCustomerException : Exception
{
    public InvalidCustomerException(string message) : base(message)
    {
    }
}
