using System;

namespace Core.Modules.Customers.Domain.Exceptions;

internal class CustomerNotFoundException : Exception
{
    public CustomerNotFoundException(Guid customerId) : base($"Customer with ID '{customerId}' was not found.")
    {
    }

    public CustomerNotFoundException(string identifier) : base($"Customer identified by '{identifier}' was not found.")
    {
    }
}
