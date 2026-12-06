using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Application;
using Core.Modules.Finance.Infrastructure.Persistence;
using Core.Modules.Finance.Domain.Contracts.Http;
using Core.Modules.Finance.Domain.Entities;
using Core.Modules.Finance.Domain.Enums;
using Core.Modules.Finance.Domain.Exceptions;
using Core.Modules.Shared.Messaging.IntegrationEvents.Finance.Events;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Finance.Tests;

public class FinanceUnitTests
{
    private readonly IFinanceContext _context;
    private readonly IMessageBus _bus;

    public FinanceUnitTests()
    {
        _context = Substitute.For<IFinanceContext>();
        _bus = Substitute.For<IMessageBus>();
    }

    [Fact]
    public void Budget_AllocateSpend_ShouldTrackAvailableAmountAndThrowWhenExceeded()
    {
        // Arrange
        var budget = Budget.Create("StockProcurement", 2026, 11, 10000m);

        // Act 1: Spend within limit
        budget.AllocateSpend(4000m);
        budget.SpentAmount.ShouldBe(4000m);
        budget.AvailableAmount.ShouldBe(6000m);

        // Act 2: Exceed available limit
        Should.Throw<BudgetExceededException>(() => budget.AllocateSpend(7000m));

        // Act 3: Release spend
        budget.ReleaseSpend(2000m);
        budget.SpentAmount.ShouldBe(2000m);
        budget.AvailableAmount.ShouldBe(8000m);
    }

    [Fact]
    public async Task ApproveRestockOrder_ShouldApproveAndPublishIntegrationEvent()
    {
        // Arrange
        var restockOrderId = Guid.NewGuid();
        var managerId = Guid.NewGuid();
        var budget = Budget.Create("StockProcurement", DateTime.UtcNow.Year, DateTime.UtcNow.Month, 50000m);
        var budgets = new List<Budget> { budget }.BuildMockDbSet();
        var authorizations = new List<PurchaseAuthorization>().BuildMockDbSet();

        _context.Budgets.Returns(budgets);
        _context.PurchaseAuthorizations.Returns(authorizations);

        var handler = new FinanceAuthorizationsHandlers(_context, _bus);
        var command = new ApproveRestockOrderCommand
        {
            RestockOrderId = restockOrderId,
            Amount = 15000m,
            BuyingManagerId = managerId,
            BuyingManagerName = "Elena Fisher"
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.RestockOrderId.ShouldBe(restockOrderId);
        result.Amount.ShouldBe(15000m);
        result.Status.ShouldBe(AuthorizationStatus.Approved.ToString());
        result.BuyingManagerName.ShouldBe("Elena Fisher");

        budget.SpentAmount.ShouldBe(15000m);
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Is<RestockOrderApprovedIntegrationEvent>(e =>
            e.RestockOrderId == restockOrderId &&
            e.ApprovedAmount == 15000m &&
            e.BuyingManagerId == managerId));
    }

    [Fact]
    public async Task DenyRestockOrder_ShouldDenyAndPublishIntegrationEvent()
    {
        // Arrange
        var restockOrderId = Guid.NewGuid();
        var managerId = Guid.NewGuid();
        var authorizations = new List<PurchaseAuthorization>().BuildMockDbSet();
        _context.PurchaseAuthorizations.Returns(authorizations);

        var handler = new FinanceAuthorizationsHandlers(_context, _bus);
        var command = new DenyRestockOrderCommand
        {
            RestockOrderId = restockOrderId,
            Amount = 25000m,
            BuyingManagerId = managerId,
            BuyingManagerName = "Elena Fisher",
            Reason = "Supplier quote exceeds benchmark by 40%"
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.RestockOrderId.ShouldBe(restockOrderId);
        result.Status.ShouldBe(AuthorizationStatus.Denied.ToString());
        result.DenialReason.ShouldBe("Supplier quote exceeds benchmark by 40%");

        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Is<RestockOrderDeniedIntegrationEvent>(e =>
            e.RestockOrderId == restockOrderId &&
            e.BuyingManagerId == managerId &&
            e.Reason == "Supplier quote exceeds benchmark by 40%"));
    }

    [Fact]
    public async Task VendorInvoice_Pay_ShouldUpdateStatusAndPaymentReference()
    {
        // Arrange
        var supplierId = Guid.NewGuid();
        var invoice = VendorInvoice.Create(
            supplierId,
            "Acme Hardware Inc",
            Guid.NewGuid(),
            "INV-2026-0099",
            4500m,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(20));

        var invoices = new List<VendorInvoice> { invoice }.BuildMockDbSet();
        _context.VendorInvoices.Returns(invoices);

        var handler = new FinanceInvoicesHandlers(_context);
        var command = new PayVendorInvoiceCommand
        {
            InvoiceId = invoice.Id,
            PaymentReference = "WIRE-TRX-883921"
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Status.ShouldBe(InvoiceStatus.Paid.ToString());
        result.PaymentReference.ShouldBe("WIRE-TRX-883921");
        invoice.Status.ShouldBe(InvoiceStatus.Paid);
        await _context.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public void VendorInvoice_Create_ShouldRejectANonPositiveAmount()
    {
        Should.Throw<InvalidFinanceOperationException>(() => VendorInvoice.Create(
            Guid.NewGuid(),
            "Acme Hardware Inc",
            null,
            "INV-0",
            0m,
            DateTime.UtcNow,
            DateTime.UtcNow.AddDays(10)));
    }

    [Fact]
    public void VendorInvoice_Pay_ShouldRejectASecondPayment()
    {
        var invoice = VendorInvoice.Create(
            Guid.NewGuid(),
            "Acme Hardware Inc",
            null,
            "INV-1",
            100m,
            DateTime.UtcNow,
            DateTime.UtcNow.AddDays(10));

        invoice.Pay("WIRE-1", DateTime.UtcNow);

        Should.Throw<InvalidFinanceOperationException>(() => invoice.Pay("WIRE-2", DateTime.UtcNow));
    }

    [Fact]
    public void PurchaseAuthorization_Approve_ShouldRejectASecondDecision()
    {
        var authorization = PurchaseAuthorization.Create(Guid.NewGuid(), 500m);
        authorization.Approve(Guid.NewGuid(), "Elena Fisher", DateTime.UtcNow);

        Should.Throw<InvalidFinanceOperationException>(() =>
            authorization.Approve(Guid.NewGuid(), "Elena Fisher", DateTime.UtcNow));
    }
}
