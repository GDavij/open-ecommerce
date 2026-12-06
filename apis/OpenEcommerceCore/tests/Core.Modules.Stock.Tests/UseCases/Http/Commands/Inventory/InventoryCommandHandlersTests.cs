using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;
using Core.Modules.Stock.Application.Http.Commands.DecrementStockUnits;
using Core.Modules.Stock.Application.Http.Commands.ReleaseStockReservation;
using Core.Modules.Stock.Application.Http.Commands.ReserveStockUnits;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DecrementStockUnits;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReleaseStockReservation;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReserveStockUnits;
using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Domain.Entities;
using Core.Modules.Stock.Domain.Entities.Product;
using Core.Modules.Stock.Domain.Exceptions.Product;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Stock.Tests.UseCases.Http.Commands.Inventory;

public class InventoryCommandHandlersTests
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IStockDateTimeProvider _dateTimeProvider;

    public InventoryCommandHandlersTests()
    {
        _dbContext = Substitute.For<IStockContext>();
        _bus = Substitute.For<IMessageBus>();
        _dateTimeProvider = Substitute.For<IStockDateTimeProvider>();
        _dateTimeProvider.UtcNow.Returns(new DateTime(2026, 11, 3, 12, 0, 0, DateTimeKind.Utc));
    }

    private Product CreateTestProduct(int stockCount, int reservedCount = 0)
    {
        var brand = Brand.Create("BrandTest", "Description");
        var product = Product.Create(
            brand: brand,
            name: "Test Laptop",
            description: "High performance laptop",
            sku: "LAP-001",
            ean: "1234567890123",
            upc: null,
            price: 1500m,
            stockUnitCount: stockCount,
            stockDateTimeProvider: _dateTimeProvider
        );
        if (reservedCount > 0)
            product.ReserveStock(reservedCount, _dateTimeProvider);
        return product;
    }

    [Fact]
    public async Task ReserveStock_ShouldIncrementReservedAndPublishEvent_WhenStockAvailable()
    {
        // Arrange
        var product = CreateTestProduct(stockCount: 10, reservedCount: 2);
        var products = new List<Product> { product }.BuildMockDbSet();
        _dbContext.Products.Returns(products);

        var handler = new ReserveStockUnitsCommandHandler(_dbContext, _bus, _dateTimeProvider);
        var command = new ReserveStockUnitsCommand
        {
            ProductId = product.Id,
            Quantity = 3,
            ExpirationTimeSpan = TimeSpan.FromMinutes(10)
        };

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        // Assert
        response.ShouldNotBeNull();
        response.ProductId.ShouldBe(product.Id);
        response.Quantity.ShouldBe(3);
        response.RemainingAvailableStock.ShouldBe(5); // 10 total - (2 initial + 3 reserved) = 5
        product.ReservedUnitCount.ShouldBe(5);

        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Is<StockReservedIntegrationEvent>(e =>
            e.ProductId == product.Id &&
            e.Quantity == 3 &&
            e.ExpiresAtUtc == _dateTimeProvider.UtcNow.AddMinutes(10)));
    }

    [Fact]
    public async Task ReserveStock_ShouldThrowInvalidProductException_WhenInsufficientStock()
    {
        // Arrange
        var product = CreateTestProduct(stockCount: 5, reservedCount: 3);
        var products = new List<Product> { product }.BuildMockDbSet();
        _dbContext.Products.Returns(products);

        var handler = new ReserveStockUnitsCommandHandler(_dbContext, _bus, _dateTimeProvider);
        var command = new ReserveStockUnitsCommand
        {
            ProductId = product.Id,
            Quantity = 3 // Available is only 5 - 3 = 2
        };

        // Act & Assert
        var ex = await Should.ThrowAsync<InvalidProductException>(() =>
            handler.Handle(command, CancellationToken.None));

        ex.Message.ShouldContain("Insufficient stock");
        product.ReservedUnitCount.ShouldBe(3);
        await _dbContext.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ReleaseStockReservation_ShouldDecrementReservedAndPublishEvent()
    {
        // Arrange
        var product = CreateTestProduct(stockCount: 10, reservedCount: 5);
        var products = new List<Product> { product }.BuildMockDbSet();
        _dbContext.Products.Returns(products);

        var handler = new ReleaseStockReservationCommandHandler(_dbContext, _bus, _dateTimeProvider);
        var reservationId = Guid.NewGuid();
        var command = new ReleaseStockReservationCommand
        {
            ReservationId = reservationId,
            ProductId = product.Id,
            Quantity = 3,
            Reason = "Checkout abandoned"
        };

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        // Assert
        response.ShouldNotBeNull();
        response.ReservationId.ShouldBe(reservationId);
        response.QuantityReleased.ShouldBe(3);
        response.CurrentAvailableStock.ShouldBe(8); // 10 total - 2 reserved = 8
        product.ReservedUnitCount.ShouldBe(2);

        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Is<StockReservationReleasedIntegrationEvent>(e =>
            e.ReservationId == reservationId &&
            e.ProductId == product.Id &&
            e.Quantity == 3 &&
            e.Reason == "Checkout abandoned"));
    }

    [Fact]
    public async Task DecrementStockUnits_ShouldDecrementBothStockAndReserved_AndPublishEvent()
    {
        // Arrange
        var product = CreateTestProduct(stockCount: 10, reservedCount: 4);
        var products = new List<Product> { product }.BuildMockDbSet();
        _dbContext.Products.Returns(products);

        var handler = new DecrementStockUnitsCommandHandler(_dbContext, _bus, _dateTimeProvider);
        var reservationId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var command = new DecrementStockUnitsCommand
        {
            ReservationId = reservationId,
            ProductId = product.Id,
            Quantity = 4,
            OrderId = orderId
        };

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        // Assert
        response.ShouldNotBeNull();
        response.ProductId.ShouldBe(product.Id);
        response.QuantityDecremented.ShouldBe(4);
        response.RemainingStockUnitCount.ShouldBe(6); // 10 - 4 = 6
        product.StockUnitCount.ShouldBe(6);
        product.ReservedUnitCount.ShouldBe(0);

        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Is<StockDecrementedIntegrationEvent>(e =>
            e.ReservationId == reservationId &&
            e.ProductId == product.Id &&
            e.Quantity == 4 &&
            e.OrderId == orderId));
    }

    [Fact]
    public async Task ReserveStock_ShouldThrow_WhenProductNotFound()
    {
        // Arrange
        var products = new List<Product>().BuildMockDbSet();
        _dbContext.Products.Returns(products);

        var handler = new ReserveStockUnitsCommandHandler(_dbContext, _bus, _dateTimeProvider);
        var command = new ReserveStockUnitsCommand
        {
            ProductId = Guid.NewGuid(),
            Quantity = 1
        };

        // Act & Assert
        await Should.ThrowAsync<InvalidProductException>(() =>
            handler.Handle(command, CancellationToken.None));
    }
}
