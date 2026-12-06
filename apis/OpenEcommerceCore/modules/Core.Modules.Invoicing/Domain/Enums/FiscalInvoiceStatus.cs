namespace Core.Modules.Invoicing.Domain.Enums;

public enum FiscalInvoiceStatus
{
    Draft = 1,
    PendingAuthorization = 2,
    Authorized = 3,
    Rejected = 4,
    Cancelled = 5
}
