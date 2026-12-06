using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Audit.Application.Http.Queries.AuditLogs;
using Core.Modules.Audit.Infrastructure.Persistence;
using Core.Modules.Audit.Domain.Contracts.Http.Queries.AuditLogs;
using Core.Modules.Audit.Domain.Entities;
using Core.Modules.Audit.Domain.Exceptions;
using Core.Modules.Audit.Application.Consumers;
using Core.Modules.Shared.Messaging.IntegrationEvents.Finance.Events;
using Core.Modules.Shared.Messaging.IntegrationEvents.Ordering.Events;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;
using Core.Modules.Shared.Messaging.IntegrationEvents.UserAccess.Events.Clients;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Audit.Tests;

public class AuditUnitTests
{
    private readonly IAuditContext _dbContext;

    public AuditUnitTests()
    {
        _dbContext = Substitute.For<IAuditContext>();
    }

    [Fact]
    public void RecordAuditLog_ShouldSetPropertiesAccurately()
    {
        // Arrange
        var actorId = Guid.NewGuid();
        var corrId = Guid.NewGuid();

        // Act
        var entry = AuditLogEntry.Record(
            moduleName: "Stock",
            action: "ProductUpdated",
            actorId: actorId,
            actorType: "Collaborator",
            ipAddress: "192.168.1.1",
            detailsJson: "{\"price\":199.99}",
            correlationId: corrId);

        // Assert
        entry.Id.ShouldNotBe(Guid.Empty);
        entry.ModuleName.ShouldBe("Stock");
        entry.Action.ShouldBe("ProductUpdated");
        entry.ActorId.ShouldBe(actorId);
        entry.ActorType.ShouldBe("Collaborator");
        entry.IpAddress.ShouldBe("192.168.1.1");
        entry.DetailsJson.ShouldBe("{\"price\":199.99}");
        entry.CorrelationId.ShouldBe(corrId);
        entry.TimestampUtc.ShouldBeInRange(DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(1));
    }

    [Fact]
    public void RecordAuditLog_ShouldRejectABlankAction()
    {
        Should.Throw<InvalidAuditEntryException>(() => AuditLogEntry.Record(
            moduleName: "Stock",
            action: " ",
            actorId: null,
            actorType: "System",
            ipAddress: null,
            detailsJson: "{}"));
    }

    [Fact]
    public async Task AuditConsumer_WhenStockReservedEventReceived_ShouldRecordEntry()
    {
        // Arrange
        var logs = new List<AuditLogEntry>().BuildMockDbSet();
        _dbContext.AuditLogs.Returns(logs);

        var consumer = new AuditIntegrationEventConsumers(_dbContext);
        var evt = new StockReservedIntegrationEvent(
            Guid.NewGuid(),
            Guid.NewGuid(),
            5,
            DateTime.UtcNow.AddMinutes(15),
            DateTime.UtcNow);

        // Act
        await consumer.Consume(evt, CancellationToken.None);

        // Assert
        await _dbContext.AuditLogs.Received(1).AddAsync(Arg.Is<AuditLogEntry>(e =>
            e.ModuleName == "Stock" &&
            e.Action == "StockReserved" &&
            e.CorrelationId == evt.ReservationId), Arg.Any<CancellationToken>());
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AuditConsumer_WhenRestockOrderApprovedEventReceived_ShouldRecordEntry()
    {
        // Arrange
        var logs = new List<AuditLogEntry>().BuildMockDbSet();
        _dbContext.AuditLogs.Returns(logs);

        var consumer = new AuditIntegrationEventConsumers(_dbContext);
        var evt = new RestockOrderApprovedIntegrationEvent(
            Guid.NewGuid(),
            1200m,
            Guid.NewGuid(),
            "Purchasing Chief",
            DateTime.UtcNow);

        // Act
        await consumer.Consume(evt, CancellationToken.None);

        // Assert
        await _dbContext.AuditLogs.Received(1).AddAsync(Arg.Is<AuditLogEntry>(e =>
            e.ModuleName == "Finance" &&
            e.Action == "RestockOrderApproved" &&
            e.ActorId == evt.BuyingManagerId &&
            e.CorrelationId == evt.RestockOrderId), Arg.Any<CancellationToken>());
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AuditConsumer_WhenOrderPlacedEventReceived_ShouldRecordEntry()
    {
        // Arrange
        var logs = new List<AuditLogEntry>().BuildMockDbSet();
        _dbContext.AuditLogs.Returns(logs);

        var consumer = new AuditIntegrationEventConsumers(_dbContext);
        var customerId = Guid.NewGuid();
        var evt = new OrderPlacedIntegrationEvent(
            Guid.NewGuid(),
            customerId,
            250m,
            DateTime.UtcNow);

        // Act
        await consumer.Consume(evt, CancellationToken.None);

        // Assert
        await _dbContext.AuditLogs.Received(1).AddAsync(Arg.Is<AuditLogEntry>(e =>
            e.ModuleName == "Ordering" &&
            e.Action == "OrderPlaced" &&
            e.ActorId == customerId &&
            e.CorrelationId == evt.OrderId), Arg.Any<CancellationToken>());
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AuditConsumer_WhenClientCreatedEventReceived_ShouldRecordEntry()
    {
        // Arrange
        var logs = new List<AuditLogEntry>().BuildMockDbSet();
        _dbContext.AuditLogs.Returns(logs);

        var consumer = new AuditIntegrationEventConsumers(_dbContext);
        var clientId = Guid.NewGuid();
        var evt = ClientCreatedIntegrationEvent.CreateEvent(
            clientId,
            Guid.NewGuid(),
            "test@client.com",
            "John",
            "Doe",
            DateTime.UtcNow);

        // Act
        await consumer.Consume(evt, CancellationToken.None);

        // Assert
        await _dbContext.AuditLogs.Received(1).AddAsync(Arg.Is<AuditLogEntry>(e =>
            e.ModuleName == "UserAccess" &&
            e.Action == "ClientCreated" &&
            e.ActorId == clientId &&
            e.CorrelationId == clientId), Arg.Any<CancellationToken>());
        await _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SearchAuditLogsQueryHandler_ShouldFilterByModuleAndAction()
    {
        // Arrange
        var targetActorId = Guid.NewGuid();
        var entries = new List<AuditLogEntry>
        {
            AuditLogEntry.Record("Stock", "ProductCreated", targetActorId, "Collaborator", null, "{}"),
            AuditLogEntry.Record("Stock", "StockReserved", null, "System", null, "{}"),
            AuditLogEntry.Record("Ordering", "OrderPlaced", targetActorId, "Client", null, "{}"),
            AuditLogEntry.Record("Finance", "RestockOrderApproved", targetActorId, "Collaborator", null, "{}")
        }.BuildMockDbSet();

        _dbContext.AuditLogs.Returns(entries);

        var handler = new SearchAuditLogsQueryHandler(_dbContext);
        var query = new SearchAuditLogsQuery(Page: 1, PageSize: 10, ModuleName: "Stock");

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Page.Count.ShouldBe(2);
        result.Page.All(l => l.ModuleName == "Stock").ShouldBeTrue();
    }
}
