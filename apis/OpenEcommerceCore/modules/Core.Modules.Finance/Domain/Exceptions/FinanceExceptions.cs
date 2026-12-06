using System;

namespace Core.Modules.Finance.Domain.Exceptions;

internal class BudgetExceededException : Exception
{
    public BudgetExceededException(string message) : base(message)
    {
    }
}

internal class PurchaseAuthorizationNotFoundException : Exception
{
    public PurchaseAuthorizationNotFoundException(Guid restockOrderId) : base($"Purchase authorization for restock order '{restockOrderId}' was not found.")
    {
    }
}

internal class VendorInvoiceNotFoundException : Exception
{
    public VendorInvoiceNotFoundException(Guid invoiceId) : base($"Vendor invoice with ID '{invoiceId}' was not found.")
    {
    }
}

internal class InvalidFinanceOperationException : Exception
{
    public InvalidFinanceOperationException(string message) : base(message)
    {
    }
}
