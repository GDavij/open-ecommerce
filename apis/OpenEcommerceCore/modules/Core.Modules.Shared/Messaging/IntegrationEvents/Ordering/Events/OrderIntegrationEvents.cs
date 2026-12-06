using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Ordering.Events;

public record OrderPlacedIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    DateTime PlacedAtUtc);

public record OrderPaidIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    decimal TotalAmount,
    DateTime PaidAtUtc,
    string? ShippingStreet = null,
    string? ShippingNumber = null,
    string? ShippingComplement = null,
    string? ShippingNeighborhood = null,
    string? ShippingCity = null,
    string? ShippingState = null,
    string? ShippingPostalCode = null,
    string? LogisticsScenarioFlag = null);

public record OrderCancelledIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    string Reason,
    DateTime CancelledAtUtc);
