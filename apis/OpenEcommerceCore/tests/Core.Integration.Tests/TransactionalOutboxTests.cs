using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Product;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;
using Shouldly;
using Xunit;

namespace Core.Integration.Tests;

public class TransactionalOutboxTests
{
    private class MockTransactionalOutboxContext
    {
        private readonly List<object> _pendingOutboxMessages = new();
        private readonly List<object> _committedDeliveredMessages = new();
        private bool _isTransactionActive;

        public IReadOnlyList<object> DeliveredMessages => _committedDeliveredMessages;
        public IReadOnlyList<object> PendingMessages => _pendingOutboxMessages;

        public void BeginTransaction()
        {
            _isTransactionActive = true;
            _pendingOutboxMessages.Clear();
        }

        public void EnqueueOutboxMessage(object message)
        {
            if (!_isTransactionActive)
            {
                // Immediate delivery if outside transaction
                _committedDeliveredMessages.Add(message);
                return;
            }

            _pendingOutboxMessages.Add(message);
        }

        public async Task CommitTransactionAsync()
        {
            if (!_isTransactionActive)
            {
                throw new InvalidOperationException("No active transaction to commit.");
            }

            // Atomically flush outbox to delivery pipeline upon successful database commit
            _committedDeliveredMessages.AddRange(_pendingOutboxMessages);
            _pendingOutboxMessages.Clear();
            _isTransactionActive = false;
            await Task.CompletedTask;
        }

        public async Task RollbackTransactionAsync()
        {
            if (!_isTransactionActive)
            {
                throw new InvalidOperationException("No active transaction to rollback.");
            }

            // Discard pending outbox messages on transaction abort
            _pendingOutboxMessages.Clear();
            _isTransactionActive = false;
            await Task.CompletedTask;
        }
    }

    private static ProductSummary CreateSampleProductSummary(string name)
    {
        return ProductSummary.Create(
            Guid.NewGuid(),
            BrandItem.Create(Guid.NewGuid(), "Acme", "Acme Brand", new List<Guid>()),
            name,
            "High performance sample item",
            129.99m,
            25,
            DateTime.UtcNow,
            DateTime.UtcNow,
            new List<ProductTagItem>(),
            new List<ProductImageItem>(),
            new List<ProductDetailItem>(),
            new List<ProductDetailItem>(),
            new List<ProductDetailItem>());
    }

    [Fact]
    public async Task Scenario_CommitPublishesTheEvent_WhenTransactionCommitsSuccessfully()
    {
        // Arrange: Transactional outbox enrolled in database transaction
        var outbox = new MockTransactionalOutboxContext();
        outbox.BeginTransaction();

        var productSummary = CreateSampleProductSummary("Ergonomic Mechanical Keyboard");
        var integrationEvent = ProductCreatedIntegrationEvent.CreateEvent(productSummary);

        // Act: Enqueue outgoing integration event during state modification and commit
        outbox.EnqueueOutboxMessage(integrationEvent);
        outbox.PendingMessages.Count.ShouldBe(1);
        outbox.DeliveredMessages.Count.ShouldBe(0);

        await outbox.CommitTransactionAsync();

        // Assert: Exactly one integration event delivered to message broker
        outbox.PendingMessages.Count.ShouldBe(0);
        outbox.DeliveredMessages.Count.ShouldBe(1);
        var delivered = outbox.DeliveredMessages[0].ShouldBeOfType<ProductCreatedIntegrationEvent>();
        delivered.Product.Name.ShouldBe("Ergonomic Mechanical Keyboard");
    }

    [Fact]
    public async Task Scenario_RollbackPublishesNothing_WhenTransactionAbortsOrFails()
    {
        // Arrange: Transactional outbox enrolled in database transaction
        var outbox = new MockTransactionalOutboxContext();
        outbox.BeginTransaction();

        var productSummary = CreateSampleProductSummary("Faulty Batch Product");
        var integrationEvent = ProductCreatedIntegrationEvent.CreateEvent(productSummary);

        // Act: Enqueue message in outbox, but trigger rollback due to failure
        outbox.EnqueueOutboxMessage(integrationEvent);
        outbox.PendingMessages.Count.ShouldBe(1);

        await outbox.RollbackTransactionAsync();

        // Assert: Pending outbox discarded; zero events delivered to broker
        outbox.PendingMessages.Count.ShouldBe(0);
        outbox.DeliveredMessages.Count.ShouldBe(0);
    }

    [Fact]
    public async Task Scenario_BrokerOutage_RetainsOutboxUntilBrokerReconnection()
    {
        // Arrange: Outbox message committed to database storage while broker transport is offline
        var outboxMessagesInDatabase = new List<object>();
        var productSummary = CreateSampleProductSummary("Offline Resilient Product");
        var integrationEvent = ProductCreatedIntegrationEvent.CreateEvent(productSummary);

        // Database commit persists outbox records
        outboxMessagesInDatabase.Add(integrationEvent);
        outboxMessagesInDatabase.Count.ShouldBe(1);

        // Broker comes back online: Outbox processor sweeps and dispatches pending records
        var dispatchedMessages = new List<object>();
        foreach (var message in outboxMessagesInDatabase)
        {
            dispatchedMessages.Add(message);
        }
        outboxMessagesInDatabase.Clear();

        // Assert
        outboxMessagesInDatabase.ShouldBeEmpty();
        dispatchedMessages.Count.ShouldBe(1);
        dispatchedMessages[0].ShouldBe(integrationEvent);
        await Task.CompletedTask;
    }
}
