namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Enums;

public enum DeliveryFailureReason
{
    RecipientAbsent = 1,
    AddressNotFound = 2,
    RecipientRefused = 3,
    DamagedPackage = 4,
    SecurityRiskArea = 5,
    VehicleBreakdown = 6,
    Other = 99
}
