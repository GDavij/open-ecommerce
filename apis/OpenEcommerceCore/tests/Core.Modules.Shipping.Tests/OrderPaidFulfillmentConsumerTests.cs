using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Ordering.Events;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;
using Core.Modules.Shipping.Application.Consumers;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Domain.Enums;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Shipping.Tests;

public class OrderPaidFulfillmentConsumerTests
{
    [Fact]
    public async Task Consume_WhenOrderPaid_CreatesShipmentInPreparingStatusAndPublishesCreatedEvent()
    {
        var context = Substitute.For<IShippingContext>();
        var bus = Substitute.For<IMessageBus>();

        var shipmentsList = new List<Shipment>();
        var shipmentsDbSet = shipmentsList.AsQueryable().BuildMockDbSet();
        context.Shipments.Returns(shipmentsDbSet);

        var consumer = new OrderPaidFulfillmentConsumer();
        var orderId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        var evt = new OrderPaidIntegrationEvent(
            orderId,
            customerId,
            299.90m,
            DateTime.UtcNow,
            "Rua Augusta",
            "1500",
            "Apt 42",
            "Consolação",
            "São Paulo",
            "SP",
            "01304-001");

        await consumer.Consume(evt, context, bus, CancellationToken.None);

        await context.Shipments.Received(1).AddAsync(Arg.Is<Shipment>(s =>
            s.OrderId == orderId &&
            s.Status == ShipmentStatus.Preparing &&
            s.RecipientAddress.Street == "Rua Augusta" &&
            s.RecipientAddress.Number == "1500" &&
            s.RecipientAddress.City == "São Paulo" &&
            s.RecipientAddress.State == "SP"), Arg.Any<CancellationToken>());

        await context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await bus.Received(1).PublishAsync(Arg.Any<ShipmentCreatedIntegrationEvent>(), Arg.Any<DeliveryOptions?>());
    }

    [Fact]
    public async Task Consume_WhenShipmentAlreadyExistsForOrder_DoesNotDuplicate()
    {
        var context = Substitute.For<IShippingContext>();
        var bus = Substitute.For<IMessageBus>();

        var orderId = Guid.NewGuid();
        var existingShipment = Shipment.Create(orderId, "Existing Carrier", new RecipientAddress
        {
            Street = "Av. Paulista",
            Number = "1000",
            Neighborhood = "Bela Vista",
            City = "São Paulo",
            State = "SP",
            PostalCode = "01310-100"
        });

        var shipments = new List<Shipment> { existingShipment }.AsQueryable().BuildMockDbSet();
        context.Shipments.Returns(shipments);

        var consumer = new OrderPaidFulfillmentConsumer();
        var evt = new OrderPaidIntegrationEvent(orderId, Guid.NewGuid(), 150m, DateTime.UtcNow);

        await consumer.Consume(evt, context, bus, CancellationToken.None);

        await context.Shipments.DidNotReceive().AddAsync(Arg.Any<Shipment>(), Arg.Any<CancellationToken>());
        await bus.DidNotReceive().PublishAsync(Arg.Any<ShipmentCreatedIntegrationEvent>(), Arg.Any<DeliveryOptions?>());
    }
}
