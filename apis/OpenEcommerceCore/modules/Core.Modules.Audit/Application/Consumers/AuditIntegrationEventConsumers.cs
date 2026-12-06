using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Audit.Infrastructure.Persistence;
using Core.Modules.Audit.Domain.Entities;
using Core.Modules.Shared.Messaging.IntegrationEvents.Finance.Events;
using Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Events;
using Core.Modules.Shared.Messaging.IntegrationEvents.Ordering.Events;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Suppliers;
using Core.Modules.Shared.Messaging.IntegrationEvents.UserAccess.Events.Clients;

namespace Core.Modules.Audit.Application.Consumers;

internal class AuditIntegrationEventConsumers(IAuditContext dbContext)
{
    public async Task Consume(StockReservedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Stock",
            action: "StockReserved",
            actorId: null,
            actorType: "System",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt),
            correlationId: evt.ReservationId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(StockDecrementedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Stock",
            action: "StockDecremented",
            actorId: null,
            actorType: "System",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt),
            correlationId: evt.ReservationId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(StockReservationReleasedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Stock",
            action: "StockReservationReleased",
            actorId: null,
            actorType: "System",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt),
            correlationId: evt.ReservationId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(OrderPlacedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Ordering",
            action: "OrderPlaced",
            actorId: evt.CustomerId,
            actorType: "Client",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt),
            correlationId: evt.OrderId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(OrderPaidIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Ordering",
            action: "OrderPaid",
            actorId: evt.CustomerId,
            actorType: "Client",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt),
            correlationId: evt.OrderId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(OrderCancelledIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Ordering",
            action: "OrderCancelled",
            actorId: evt.CustomerId,
            actorType: "Client",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt),
            correlationId: evt.OrderId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(RestockOrderApprovedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Finance",
            action: "RestockOrderApproved",
            actorId: evt.BuyingManagerId,
            actorType: "Collaborator",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt),
            correlationId: evt.RestockOrderId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(RestockOrderDeniedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Finance",
            action: "RestockOrderDenied",
            actorId: evt.BuyingManagerId,
            actorType: "Collaborator",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt),
            correlationId: evt.RestockOrderId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(ClientCreatedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "UserAccess",
            action: "ClientCreated",
            actorId: evt.ClientId,
            actorType: "Client",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(new { evt.ClientId, evt.Email, evt.FirstName, evt.LastName }),
            correlationId: evt.ClientId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(SupplierCreatedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Stock",
            action: "SupplierCreated",
            actorId: evt.Id,
            actorType: "Collaborator",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(new { evt.Id, evt.Name, evt.Email }),
            correlationId: evt.Id);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(FiscalDocumentAuditedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Invoicing",
            action: "FiscalDocumentAudited",
            actorId: null,
            actorType: "System",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt.FiscalDocumentAudited),
            correlationId: evt.FiscalDocumentAudited.FiscalInvoiceId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(ShipperReceiverFiscalValidatedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Invoicing",
            action: "ShipperReceiverFiscalValidated",
            actorId: null,
            actorType: "System",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt.ShipperReceiverValidation),
            correlationId: evt.ShipperReceiverValidation.ValidationId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events.ShipmentFiscalIntakeApprovedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Shipping",
            action: "ShipmentFiscalIntakeApproved",
            actorId: null,
            actorType: "System",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt.ShipmentFiscalIntakeApproved),
            correlationId: evt.ShipmentFiscalIntakeApproved.ShipmentId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events.ShipmentDeliveryFailedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Shipping",
            action: "ShipmentDeliveryFailed",
            actorId: null,
            actorType: "Courier",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt.ShipmentDeliveryFailed),
            correlationId: evt.ShipmentDeliveryFailed.ShipmentId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events.ShipmentReturnedToSenderIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Shipping",
            action: "ShipmentReturnedToSender",
            actorId: null,
            actorType: "System",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt.ShipmentReturnedToSender),
            correlationId: evt.ShipmentReturnedToSender.ShipmentId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events.DeliveryManifestCreatedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Shipping",
            action: "DeliveryManifestCreated",
            actorId: evt.DeliveryManifestCreated.CourierId,
            actorType: "HubOperator",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt.DeliveryManifestCreated),
            correlationId: evt.DeliveryManifestCreated.ManifestId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task Consume(Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events.DeliveryManifestDispatchedIntegrationEvent evt, CancellationToken cancellationToken)
    {
        var entry = AuditLogEntry.Record(
            moduleName: "Shipping",
            action: "DeliveryManifestDispatched",
            actorId: evt.DeliveryManifestDispatched.CourierId,
            actorType: "Courier",
            ipAddress: null,
            detailsJson: JsonSerializer.Serialize(evt.DeliveryManifestDispatched),
            correlationId: evt.DeliveryManifestDispatched.ManifestId);

        await dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
