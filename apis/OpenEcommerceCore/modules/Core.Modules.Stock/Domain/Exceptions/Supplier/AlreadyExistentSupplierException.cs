using System;

namespace Core.Modules.Stock.Domain.Exceptions.Supplier;

internal class AlreadyExistentSupplierException : Exception
{
    public AlreadyExistentSupplierException(string supplierName) : base($"Found an existent Supplier with {supplierName} Name, conflict exception")
    {}
}
