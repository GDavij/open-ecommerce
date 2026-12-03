using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Finance.Events;

public record RestockOrderApprovedIntegrationEvent(
    Guid RestockOrderId,
    decimal ApprovedAmount,
    Guid BuyingManagerId,
    string BuyingManagerName,
    DateTime ApprovedAtUtc);

public record RestockOrderDeniedIntegrationEvent(
    Guid RestockOrderId,
    Guid BuyingManagerId,
    string Reason,
    DateTime DeniedAtUtc);
