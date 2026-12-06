namespace Core.Modules.Shipping.Domain.Enums;

public enum ShipmentStatus
{
    Preparing = 1,
    Dispatched = 2,
    InTransit = 3,
    OutForDelivery = 4,
    Delivered = 5,
    Failed = 6,
    DeliveryAttemptFailed = 7,
    ReturnedToSender = 8
}
