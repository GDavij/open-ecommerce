namespace Core.Modules.Finance.Domain.Enums;

public enum AuthorizationStatus
{
    Pending = 0,
    Approved = 1,
    Denied = 2
}

public enum InvoiceStatus
{
    Pending = 0,
    Paid = 1,
    Overdue = 2,
    Cancelled = 3
}
