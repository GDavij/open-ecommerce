using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Finance.Events;
using Core.Modules.Stock.Application.Http.Commands.RestockOrders;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.RestockOrders;
using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Domain.Entities;
using Core.Modules.Stock.Domain.Entities.Product;
using Core.Modules.Stock.Domain.Entities.RestockOrder;
using Core.Modules.Stock.Domain.Enums;
using Core.Modules.Stock.Domain.Exceptions.Product;
using Core.Modules.Stock.Application.Consumers;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Stock.Tests.UseCases.Http.Commands.RestockOrders;

public class RestockOrderCommandHandlersTests
{
    private readonly IStockContext _dbContext;
    private readonly IStockDateTimeProvider _dateTimeProvider;

    public RestockOrderCommandHandlersTests()
    {
        _dbContext = Substitute.For<IStockContext>();
        _dateTimeProvider = Substitute.For<IStockDateTimeProvider>();
        _dateTimeProvider.UtcNow.Returns(new DateTime(2026, 11, 3, 12, 0, 0, DateTimeKind.Utc));
    }

    private Product CreateTestProduct(Guid productId, int stockCount)
    {
        var brand = Brand.Create("BrandTest", "Description");
        var product = Product.Create(
            brand: brand,
            name: "Test Part",
            description: "High quality spare part",
            sku: "PART-001",
            ean: "1234567890123",
            upc: null,
            price: 50m,
            stockUnitCount: stockCount,
            stockDateTimeProvider: _dateTimeProvider
        );
        typeof(Product).GetProperty("Id")!.SetValue(product, productId);
        return product;
    }

    [Fact]
    public async Task CreateRestockOrder_ShouldCalculateTotalCostAndSavePendingApproval()
    {
        // Arrange
        var supplierId = Guid.NewGuid();
        var prod1 = Guid.NewGuid();
        var prod2 = Guid.NewGuid();

        var ordersList = new List<RestockOrder>();
        var ordersMock = ordersList.BuildMockDbSet();
        _dbContext.RestockOrders.Returns(ordersMock);

        var handler = new CreateRestockOrderCommandHandler(_dbContext, _dateTimeProvider);
        var command = new CreateRestockOrderCommand(supplierId, new List<CreateRestockOrderItem>
        {
            new(prod1, 10, 20m), // 200
            new(prod2, 5, 50m)   // 250 -> Total 450
        });

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.SupplierId.ShouldBe(supplierId);
        result.Status.ShouldBe(RestockOrderStatus.PendingFinancialApproval);
        result.TotalExpectedCost.ShouldBe(450m);
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CancelRestockOrder_WhenPending_ShouldCancelOrder()
    {
        // Arrange
        var order = RestockOrder.Create(Guid.NewGuid(), new List<RestockOrderItem>(), 100m, _dateTimeProvider.UtcNow);
        var ordersMock = new List<RestockOrder> { order }.BuildMockDbSet();
        _dbContext.RestockOrders.Returns(ordersMock);

        var handler = new CancelRestockOrderCommandHandler(_dbContext, _dateTimeProvider);
        var command = new CancelRestockOrderCommand(order.Id);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(RestockOrderStatus.Cancelled);
        order.Status.ShouldBe(RestockOrderStatus.Cancelled);
        order.CancelledAt.ShouldNotBeNull();
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CancelRestockOrder_WhenNotPending_ShouldThrowInvalidProductException()
    {
        // Arrange
        var order = RestockOrder.Create(Guid.NewGuid(), new List<RestockOrderItem>(), 100m, _dateTimeProvider.UtcNow);
        order.Approve(_dateTimeProvider.UtcNow);
        var ordersMock = new List<RestockOrder> { order }.BuildMockDbSet();
        _dbContext.RestockOrders.Returns(ordersMock);

        var handler = new CancelRestockOrderCommandHandler(_dbContext, _dateTimeProvider);
        var command = new CancelRestockOrderCommand(order.Id);

        // Act & Assert
        await Should.ThrowAsync<InvalidProductException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task SendDemandMessage_WhenApproved_ShouldAddMessageAndTransitionToDemandSentToSupplier()
    {
        // Arrange
        var order = RestockOrder.Create(Guid.NewGuid(), new List<RestockOrderItem>(), 100m, _dateTimeProvider.UtcNow);
        order.Approve(_dateTimeProvider.UtcNow);
        var ordersMock = new List<RestockOrder> { order }.BuildMockDbSet();
        _dbContext.RestockOrders.Returns(ordersMock);

        var handler = new SendDemandMessageCommandHandler(_dbContext, _dateTimeProvider);
        var collaboratorId = Guid.NewGuid();
        var command = new SendDemandMessageCommand(order.Id, collaboratorId, "Procurement", "Please expedite delivery.");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(RestockOrderStatus.DemandSentToSupplier);
        order.Status.ShouldBe(RestockOrderStatus.DemandSentToSupplier);
        order.Messages.Count.ShouldBe(1);
        order.Messages[0].Content.ShouldBe("Please expedite delivery.");
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ReceiveRestockShipment_WhenDispatched_ShouldIncrementProductStockAndFulfillOrder()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = CreateTestProduct(productId, 10);
        var productsMock = new List<Product> { product }.BuildMockDbSet();
        _dbContext.Products.Returns(productsMock);

        var item = RestockOrderItem.Create(productId, 25, 30m);
        var order = RestockOrder.Create(Guid.NewGuid(), new List<RestockOrderItem> { item }, 750m, _dateTimeProvider.UtcNow);
        order.Approve(_dateTimeProvider.UtcNow);
        order.SendDemandMessage(Guid.NewGuid(), "Purchasing", "Ordered", _dateTimeProvider.UtcNow);

        var ordersMock = new List<RestockOrder> { order }.BuildMockDbSet();
        _dbContext.RestockOrders.Returns(ordersMock);

        var handler = new ReceiveRestockShipmentCommandHandler(_dbContext, _dateTimeProvider);
        var command = new ReceiveRestockShipmentCommand(order.Id);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Status.ShouldBe(RestockOrderStatus.Fulfilled);
        order.Status.ShouldBe(RestockOrderStatus.Fulfilled);
        order.FulfilledAt.ShouldNotBeNull();
        product.StockUnitCount.ShouldBe(35); // 10 + 25 = 35
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ReceiveRestockShipment_WhenPending_ShouldThrowInvalidProductException()
    {
        // Arrange
        var order = RestockOrder.Create(Guid.NewGuid(), new List<RestockOrderItem>(), 100m, _dateTimeProvider.UtcNow);
        var ordersMock = new List<RestockOrder> { order }.BuildMockDbSet();
        _dbContext.RestockOrders.Returns(ordersMock);

        var handler = new ReceiveRestockShipmentCommandHandler(_dbContext, _dateTimeProvider);
        var command = new ReceiveRestockShipmentCommand(order.Id);

        // Act & Assert
        await Should.ThrowAsync<InvalidProductException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task RestockOrderApprovedConsumer_ShouldApproveOrder()
    {
        // Arrange
        var order = RestockOrder.Create(Guid.NewGuid(), new List<RestockOrderItem>(), 500m, _dateTimeProvider.UtcNow);
        var ordersMock = new List<RestockOrder> { order }.BuildMockDbSet();
        _dbContext.RestockOrders.Returns(ordersMock);

        var consumer = new RestockOrderApprovedConsumer(_dbContext);
        var evt = new RestockOrderApprovedIntegrationEvent(
            order.Id,
            500m,
            Guid.NewGuid(),
            "Finance Officer",
            DateTime.UtcNow);

        // Act
        await consumer.Consume(evt, CancellationToken.None);

        // Assert
        order.Status.ShouldBe(RestockOrderStatus.ApprovedForFulfillment);
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RestockOrderDeniedConsumer_ShouldDenyOrder()
    {
        // Arrange
        var order = RestockOrder.Create(Guid.NewGuid(), new List<RestockOrderItem>(), 500m, _dateTimeProvider.UtcNow);
        var ordersMock = new List<RestockOrder> { order }.BuildMockDbSet();
        _dbContext.RestockOrders.Returns(ordersMock);

        var consumer = new RestockOrderDeniedConsumer(_dbContext);
        var evt = new RestockOrderDeniedIntegrationEvent(
            order.Id,
            Guid.NewGuid(),
            "Budget exceeded for Q4",
            DateTime.UtcNow);

        // Act
        await consumer.Consume(evt, CancellationToken.None);

        // Assert
        order.Status.ShouldBe(RestockOrderStatus.RejectedByFinance);
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
