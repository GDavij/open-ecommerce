namespace Core.Modules.Ordering.Domain.Enums;

public enum FulfillmentStatus
{
    Unfulfilled = 0,
    Processing = 1,
    Shipped = 2,
    Delivered = 3,
    Cancelled = 4
}
