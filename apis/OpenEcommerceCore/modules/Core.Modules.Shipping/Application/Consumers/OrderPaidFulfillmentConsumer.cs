using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Ordering.Events;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using ScenarioControl;
using Wolverine;

namespace Core.Modules.Shipping.Application.Consumers;

public class OrderPaidFulfillmentConsumer
{
    public async Task Consume(
        OrderPaidIntegrationEvent evt,
        IShippingContext context,
        IMessageBus bus,
        CancellationToken cancellationToken,
        IScenarioControl? control = null,
        IHttpClientFactory? httpFactory = null,
        IHttpContextAccessor? httpContext = null,
        IHostEnvironment? environment = null)
    {
        var existing = await context.Shipments.FirstOrDefaultAsync(s => s.OrderId == evt.OrderId, cancellationToken);
        if (existing != null)
            return;

        var header = evt.LogisticsScenarioFlag;
        if (string.IsNullOrWhiteSpace(header))
            header = httpContext?.HttpContext?.Request.Headers[ScenarioServices.LogisticsHeader].ToString();
        var decision = control?.Resolve(ScenarioServices.Logistics, header, environment?.EnvironmentName);
        string? trackingNumber = null;
        var carrierName = "Standard Logistics";
        if (decision is { Forced: true })
        {
            if (httpFactory is null)
                return;

            ScenarioAnswer answer;
            try
            {
                answer = ScenarioDoubleClient.Post(
                    httpFactory.CreateClient(ScenarioServices.LogisticsClient),
                    "/v1/dispatch",
                    header,
                    evt.OrderId.ToString());
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
            {
                return;
            }

            if (!answer.Approved)
                return;

            trackingNumber = answer.TrackingNumber;
            carrierName = "Scenario Logistics Double";
        }

        var address = new RecipientAddress
        {
            Street = !string.IsNullOrWhiteSpace(evt.ShippingStreet) ? evt.ShippingStreet : "Av. Paulista",
            Number = !string.IsNullOrWhiteSpace(evt.ShippingNumber) ? evt.ShippingNumber : "1000",
            Complement = evt.ShippingComplement,
            Neighborhood = !string.IsNullOrWhiteSpace(evt.ShippingNeighborhood) ? evt.ShippingNeighborhood : "Bela Vista",
            City = !string.IsNullOrWhiteSpace(evt.ShippingCity) ? evt.ShippingCity : "São Paulo",
            State = !string.IsNullOrWhiteSpace(evt.ShippingState) ? evt.ShippingState : "SP",
            PostalCode = !string.IsNullOrWhiteSpace(evt.ShippingPostalCode) ? evt.ShippingPostalCode : "01310-100"
        };

        var shipment = Shipment.Create(
            evt.OrderId,
            carrierName,
            address,
            customTrackingNumber: trackingNumber,
            estimatedDelivery: DateTime.UtcNow.AddDays(3));

        await context.Shipments.AddAsync(shipment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        await bus.PublishAsync(ShipmentCreatedIntegrationEvent.CreateEvent(new ShipmentCreatedDto
        {
            ShipmentId = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            CarrierName = shipment.CarrierName,
            CreatedAt = shipment.CreatedAt
        }));
    }
}
