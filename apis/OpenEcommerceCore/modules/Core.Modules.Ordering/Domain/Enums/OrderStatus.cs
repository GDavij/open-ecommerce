namespace Core.Modules.Ordering.Domain.Enums;

public enum OrderStatus
{
    Draft = 0,
    PendingPayment = 1,
    Paid = 2,
    Cancelled = 3,
    Completed = 4
}
