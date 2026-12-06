namespace Core.Modules.Stock.Domain.Enums;

public enum RestockOrderStatus
{
    PendingFinancialApproval = 1,
    ApprovedForFulfillment = 2,
    DemandSentToSupplier = 3,
    Fulfilled = 4,
    RejectedByFinance = 5,
    Cancelled = 6
}
