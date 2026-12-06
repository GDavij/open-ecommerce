using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Application.Commands.Cart;
using Core.Modules.Ordering.Application.Commands.Checkout;
using Core.Modules.Ordering.Infrastructure.Persistence;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.AddCartItem;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;
using Core.Modules.Ordering.Domain.Entities;
using Core.Modules.Ordering.Domain.Enums;
using Core.Modules.Ordering.Infrastructure.Contexts;
using Core.Modules.Shared.Messaging.Commands.Stock;
using Core.Modules.Shared.Messaging.IntegrationEvents.Ordering.Events;
using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Xunit;

namespace Core.Modules.Ordering.Tests;

public class OrderCheckoutSagaTests
{
    private readonly IOrderingContext _context;
    private readonly IMessageBus _bus;

    public OrderCheckoutSagaTests()
    {
        _context = Substitute.For<IOrderingContext>();
        _bus = Substitute.For<IMessageBus>();
    }

    [Fact]
    public void ShoppingCart_ShouldCalculateSubtotalAndManageItems()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var cart = ShoppingCart.Create(customerId);
        var p1 = Guid.NewGuid();
        var p2 = Guid.NewGuid();

        // Act & Assert 1: Add items
        cart.AddItem(p1, "Mechanical Keyboard", 120m, 2);
        cart.AddItem(p2, "Wireless Mouse", 50m, 1);

        cart.Items.Count.ShouldBe(2);
        cart.Subtotal.ShouldBe(290m); // (120*2) + (50*1) = 290

        // Act & Assert 2: Update item quantity
        cart.UpdateItemQuantity(p1, 1);
        cart.Subtotal.ShouldBe(170m); // (120*1) + (50*1) = 170

        // Act & Assert 3: Remove item
        cart.RemoveItem(p2);
        cart.Items.Count.ShouldBe(1);
        cart.Subtotal.ShouldBe(120m);

        // Act & Assert 4: Clear cart
        cart.Clear();
        cart.Items.ShouldBeEmpty();
        cart.Subtotal.ShouldBe(0m);
    }

    [Fact]
    public async Task Checkout_ShouldReserveStock_ChargePayment_CreateOrder_DecrementStock_AndClearCart_WhenSuccessful()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var cart = ShoppingCart.Create(customerId);
        var p1 = Guid.NewGuid();
        var p2 = Guid.NewGuid();
        cart.AddItem(p1, "Monitor 4K", 400m, 1);
        cart.AddItem(p2, "HDMI Cable", 20m, 2);

        var carts = new List<ShoppingCart> { cart }.BuildMockDbSet();
        var orders = new List<Order>().BuildMockDbSet();
        _context.ShoppingCarts.Returns(carts);
        _context.Orders.Returns(orders);

        // Mock Wolverine stock reservation responses
        var res1 = Guid.NewGuid();
        var res2 = Guid.NewGuid();
        _bus.InvokeAsync<ReserveStockUnitsIntegrationResponse>(
            Arg.Is<ReserveStockUnitsIntegrationCommand>(c => c.ProductId == p1),
            Arg.Any<CancellationToken>())
            .Returns(new ReserveStockUnitsIntegrationResponse(true, res1, p1, 1, 9, DateTime.UtcNow.AddMinutes(15)));

        _bus.InvokeAsync<ReserveStockUnitsIntegrationResponse>(
            Arg.Is<ReserveStockUnitsIntegrationCommand>(c => c.ProductId == p2),
            Arg.Any<CancellationToken>())
            .Returns(new ReserveStockUnitsIntegrationResponse(true, res2, p2, 2, 18, DateTime.UtcNow.AddMinutes(15)));

        _bus.InvokeAsync<DecrementStockUnitsIntegrationResponse>(
            Arg.Any<DecrementStockUnitsIntegrationCommand>(),
            Arg.Any<CancellationToken>())
            .Returns(call => new DecrementStockUnitsIntegrationResponse(true, Guid.NewGuid(), 1, 9));

        var handler = new CheckoutOrderCommandHandler(_context, _bus);
        var command = new CheckoutOrderCommand
        {
            CustomerId = customerId,
            ShippingStreet = "Market Street 100",
            ShippingNeighbourhood = "Downtown",
            ShippingState = "NY",
            ShippingZipCode = 10001,
            PaymentMethod = "CreditCard"
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Success.ShouldBeTrue();
        result.OrderId.ShouldNotBeNull();
        result.TotalAmount.ShouldBe(440m); // 400 + (20*2) = 440
        result.Status.ShouldBe("Paid");

        // Verify Order was created and saved
        _context.Orders.Received(1).Add(Arg.Is<Order>(o =>
            o.CustomerId == customerId &&
            o.TotalAmount == 440m &&
            o.Status == OrderStatus.Paid &&
            o.Items.Count == 2));

        // Verify stock decremented for both items
        await _bus.Received(2).InvokeAsync<DecrementStockUnitsIntegrationResponse>(
            Arg.Any<DecrementStockUnitsIntegrationCommand>(),
            Arg.Any<CancellationToken>());

        // Verify cart is cleared
        cart.Items.ShouldBeEmpty();
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());

        // Verify events published
        await _bus.Received(1).PublishAsync(Arg.Is<OrderPlacedIntegrationEvent>(e => e.CustomerId == customerId && e.TotalAmount == 440m));
        await _bus.Received(1).PublishAsync(Arg.Is<OrderPaidIntegrationEvent>(e => e.CustomerId == customerId && e.TotalAmount == 440m));
    }

    [Fact]
    public async Task Checkout_ShouldCompensateAndReleaseReservations_WhenPaymentFails()
    {
        var customerId = Guid.NewGuid();
        var firstProductId = Guid.NewGuid();
        var secondProductId = Guid.NewGuid();
        var firstReservationId = Guid.NewGuid();
        var secondReservationId = Guid.NewGuid();
        var expiresAt = DateTime.UtcNow.AddMinutes(15);
        var cart = ShoppingCart.Create(customerId);
        cart.AddItem(firstProductId, "Smartphone Pro", 999m, 1);
        cart.AddItem(secondProductId, "Desk lamp", 80m, 2);

        var carts = new List<ShoppingCart> { cart }.BuildMockDbSet();
        var orders = new List<Order>().BuildMockDbSet();
        _context.ShoppingCarts.Returns(carts);
        _context.Orders.Returns(orders);
        _bus.InvokeAsync<ReserveStockUnitsIntegrationResponse>(
                Arg.Is<ReserveStockUnitsIntegrationCommand>(command =>
                    command.ProductId == firstProductId && command.Quantity == 1),
                Arg.Any<CancellationToken>())
            .Returns(new ReserveStockUnitsIntegrationResponse(true, firstReservationId, firstProductId, 1, 4, expiresAt));
        _bus.InvokeAsync<ReserveStockUnitsIntegrationResponse>(
                Arg.Is<ReserveStockUnitsIntegrationCommand>(command =>
                    command.ProductId == secondProductId && command.Quantity == 2),
                Arg.Any<CancellationToken>())
            .Returns(new ReserveStockUnitsIntegrationResponse(true, secondReservationId, secondProductId, 2, 3, expiresAt));
        _bus.InvokeAsync<ReleaseStockReservationIntegrationResponse>(
                Arg.Any<ReleaseStockReservationIntegrationCommand>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var command = call.Arg<ReleaseStockReservationIntegrationCommand>();
                return new ReleaseStockReservationIntegrationResponse(true, command.ReservationId, command.ProductId, command.Quantity);
            });

        var handler = new CheckoutOrderCommandHandler(_context, _bus);
        var result = await handler.Handle(new CheckoutOrderCommand
        {
            CustomerId = customerId,
            ShippingStreet = "Ocean Drive 500",
            ShippingNeighbourhood = "South Beach",
            ShippingState = "FL",
            ShippingZipCode = 33139,
            PaymentMethod = LocalPaymentAuthorizer.DeclinedMethod
        }, CancellationToken.None);

        result.Success.ShouldBeFalse();
        result.Status.ShouldBe("PaymentDeclined");
        result.OrderId.ShouldBeNull();
        result.FailureReason.ShouldNotBeNull().ShouldContain("Payment authorization declined");

        await _bus.Received(2).InvokeAsync<ReleaseStockReservationIntegrationResponse>(
            Arg.Any<ReleaseStockReservationIntegrationCommand>(), Arg.Any<CancellationToken>());
        await _bus.Received(1).InvokeAsync<ReleaseStockReservationIntegrationResponse>(
            Arg.Is<ReleaseStockReservationIntegrationCommand>(command =>
                command.ReservationId == firstReservationId && command.ProductId == firstProductId && command.Quantity == 1),
            Arg.Any<CancellationToken>());
        await _bus.Received(1).InvokeAsync<ReleaseStockReservationIntegrationResponse>(
            Arg.Is<ReleaseStockReservationIntegrationCommand>(command =>
                command.ReservationId == secondReservationId && command.ProductId == secondProductId && command.Quantity == 2),
            Arg.Any<CancellationToken>());

        cart.Items.Count.ShouldBe(2);
        cart.Items.ShouldContain(item => item.ProductId == firstProductId && item.Quantity == 1);
        cart.Items.ShouldContain(item => item.ProductId == secondProductId && item.Quantity == 2);
        _context.Orders.DidNotReceive().Add(Arg.Any<Order>());
        await _context.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.DidNotReceive().PublishAsync(Arg.Any<OrderPlacedIntegrationEvent>());
        await _bus.DidNotReceive().PublishAsync(Arg.Any<OrderPaidIntegrationEvent>());
    }

    [Fact]
    public async Task Checkout_ShouldCompensateAndFail_WhenStockReservationFails()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var cart = ShoppingCart.Create(customerId);
        var p1 = Guid.NewGuid();
        var p2 = Guid.NewGuid();
        cart.AddItem(p1, "Available Item", 50m, 1);
        cart.AddItem(p2, "Out of Stock Item", 100m, 5);

        var carts = new List<ShoppingCart> { cart }.BuildMockDbSet();
        _context.ShoppingCarts.Returns(carts);

        var res1 = Guid.NewGuid();
        // Item 1 succeeds
        _bus.InvokeAsync<ReserveStockUnitsIntegrationResponse>(
            Arg.Is<ReserveStockUnitsIntegrationCommand>(c => c.ProductId == p1),
            Arg.Any<CancellationToken>())
            .Returns(new ReserveStockUnitsIntegrationResponse(true, res1, p1, 1, 10, DateTime.UtcNow.AddMinutes(15)));

        // Item 2 fails due to stock shortage
        _bus.InvokeAsync<ReserveStockUnitsIntegrationResponse>(
            Arg.Is<ReserveStockUnitsIntegrationCommand>(c => c.ProductId == p2),
            Arg.Any<CancellationToken>())
            .Returns(new ReserveStockUnitsIntegrationResponse(false, Guid.Empty, p2, 5, 0, DateTime.UtcNow, "Insufficient stock"));

        _bus.InvokeAsync<ReleaseStockReservationIntegrationResponse>(
            Arg.Any<ReleaseStockReservationIntegrationCommand>(),
            Arg.Any<CancellationToken>())
            .Returns(new ReleaseStockReservationIntegrationResponse(true, res1, p1, 1));

        var handler = new CheckoutOrderCommandHandler(_context, _bus);
        var command = new CheckoutOrderCommand
        {
            CustomerId = customerId,
            ShippingStreet = "Broadway 200",
            ShippingNeighbourhood = "Manhattan",
            ShippingState = "NY",
            ShippingZipCode = 10002
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Success.ShouldBeFalse();
        result.FailureReason.ShouldNotBeNull().ShouldContain("Stock reservation failed");

        // Verify compensation: Item 1 was released back to inventory
        await _bus.Received(1).InvokeAsync<ReleaseStockReservationIntegrationResponse>(
            Arg.Is<ReleaseStockReservationIntegrationCommand>(c => c.ReservationId == res1 && c.ProductId == p1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Checkout_ShouldReturnFailure_WhenCartIsEmpty()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var cart = ShoppingCart.Create(customerId); // Empty cart
        var carts = new List<ShoppingCart> { cart }.BuildMockDbSet();
        _context.ShoppingCarts.Returns(carts);

        var handler = new CheckoutOrderCommandHandler(_context, _bus);
        var command = new CheckoutOrderCommand
        {
            CustomerId = customerId,
            ShippingStreet = "Street",
            ShippingNeighbourhood = "Neighbourhood",
            ShippingState = "CA",
            ShippingZipCode = 90210
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.ShouldBeFalse();
        result.FailureReason.ShouldNotBeNull().ShouldContain("empty");
    }

    [Fact]
    public async Task PublishAndSave_ShouldEnrollTheOrderContextInTheOutbox()
    {
        var options = new DbContextOptionsBuilder<OrderingContext>()
            .UseNpgsql("Host=127.0.0.1;Port=1;Database=none;Username=postgres;Password=postgres")
            .Options;
        await using var context = new OrderingContext(options);
        var bus = Substitute.For<IMessageBus>();
        var outbox = Substitute.For<IDbContextOutbox>();
        var placed = new OrderPlacedIntegrationEvent(Guid.NewGuid(), Guid.NewGuid(), 12m, DateTime.UtcNow);
        var paid = new OrderPaidIntegrationEvent(placed.OrderId, placed.CustomerId, 12m, DateTime.UtcNow, "Rua A");

        await CheckoutOrderCommandHandler.PublishAndSaveAsync(
            context, bus, outbox, placed, paid, CancellationToken.None);

        outbox.Received(1).Enroll(context);
        await bus.Received(1).PublishAsync(placed);
        await bus.Received(1).PublishAsync(paid);
        await outbox.Received(1).SaveChangesAndFlushMessagesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Checkout_ShouldReleaseStockAndSkipTheOrder_WhenDecrementFails()
    {
        var customerId = Guid.NewGuid();
        var cart = ShoppingCart.Create(customerId);
        var productId = Guid.NewGuid();
        cart.AddItem(productId, "Desk lamp", 80m, 1);
        var carts = new List<ShoppingCart> { cart }.BuildMockDbSet();
        var orders = new List<Order>().BuildMockDbSet();
        _context.ShoppingCarts.Returns(carts);
        _context.Orders.Returns(orders);

        var reservationId = Guid.NewGuid();
        _bus.InvokeAsync<ReserveStockUnitsIntegrationResponse>(
                Arg.Any<ReserveStockUnitsIntegrationCommand>(),
                Arg.Any<CancellationToken>())
            .Returns(new ReserveStockUnitsIntegrationResponse(true, reservationId, productId, 1, 4, DateTime.UtcNow.AddMinutes(15)));
        _bus.InvokeAsync<DecrementStockUnitsIntegrationResponse>(
                Arg.Any<DecrementStockUnitsIntegrationCommand>(),
                Arg.Any<CancellationToken>())
            .Returns(new DecrementStockUnitsIntegrationResponse(false, productId, 0, 4, "reservation expired"));
        _bus.InvokeAsync<ReleaseStockReservationIntegrationResponse>(
                Arg.Any<ReleaseStockReservationIntegrationCommand>(),
                Arg.Any<CancellationToken>())
            .Returns(new ReleaseStockReservationIntegrationResponse(true, reservationId, productId, 1));

        var handler = new CheckoutOrderCommandHandler(_context, _bus);
        var result = await handler.Handle(new CheckoutOrderCommand
        {
            CustomerId = customerId,
            ShippingStreet = "Rua A",
            ShippingNeighbourhood = "Centro",
            ShippingState = "SP",
            ShippingZipCode = 01001000
        }, CancellationToken.None);

        result.Success.ShouldBeFalse();
        result.OrderId.ShouldBeNull();
        result.FailureReason.ShouldNotBeNull().ShouldContain("reservation expired");
        _context.Orders.DidNotReceive().Add(Arg.Any<Order>());
        await _context.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).InvokeAsync<ReleaseStockReservationIntegrationResponse>(
            Arg.Is<ReleaseStockReservationIntegrationCommand>(command => command.ReservationId == reservationId),
            Arg.Any<CancellationToken>());
    }
}
