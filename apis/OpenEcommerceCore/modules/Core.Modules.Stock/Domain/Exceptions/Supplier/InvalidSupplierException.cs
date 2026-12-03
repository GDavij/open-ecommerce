using System;

namespace Core.Modules.Stock.Domain.Exceptions.Supplier;

internal class InvalidSupplierException : Exception
{
    public InvalidSupplierException(Guid id) : base($"The supplier with ID {id} was not found or is invalid.")
    {}
}
