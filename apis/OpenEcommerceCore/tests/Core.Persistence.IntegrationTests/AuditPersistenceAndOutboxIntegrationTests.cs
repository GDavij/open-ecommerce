using Core.Modules.Audit.Application.Consumers;
using Core.Modules.Audit.Domain.Entities;
using Core.Modules.Audit.Infrastructure.Contexts;
using Core.Modules.Audit.Infrastructure.Persistence;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Reservations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shouldly;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;
using Xunit;

namespace Core.Persistence.IntegrationTests;

[Collection(MessagingInfraCollection.Name)]
public sealed class AuditPersistenceAndOutboxIntegrationTests(MessagingInfraFixture fixture)
{
    private static async Task EnsureAuditSchemaAsync(AuditContext db)
    {
        await db.Database.EnsureCreatedAsync();
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "AuditLogs" (
                "Id" uuid PRIMARY KEY,
                "TimestampUtc" timestamp with time zone NOT NULL,
                "ModuleName" varchar(100) NOT NULL,
                "Action" varchar(150) NOT NULL,
                "ActorId" uuid NULL,
                "ActorType" varchar(50) NOT NULL,
                "IpAddress" varchar(45) NULL,
                "DetailsJson" text NOT NULL,
                "CorrelationId" uuid NULL
            );
            CREATE INDEX IF NOT EXISTS "IX_AuditLogs_TimestampUtc" ON "AuditLogs" ("TimestampUtc");
            CREATE INDEX IF NOT EXISTS "IX_AuditLogs_ModuleName" ON "AuditLogs" ("ModuleName");
            CREATE INDEX IF NOT EXISTS "IX_AuditLogs_Action" ON "AuditLogs" ("Action");
            CREATE INDEX IF NOT EXISTS "IX_AuditLogs_ActorId" ON "AuditLogs" ("ActorId");
            """);
    }

    [Fact]
    public async Task AuditContext_ShouldPersistAndQueryAuditLogEntry_WhenBackedByPostgreSql()
    {
        var options = new DbContextOptionsBuilder<AuditContext>()
            .UseNpgsql(fixture.PostgresConnectionString)
            .Options;

        await using (var setupContext = new AuditContext(options))
        {
            await EnsureAuditSchemaAsync(setupContext);
        }

        var correlationId = Guid.NewGuid();
        var entry = AuditLogEntry.Record(
            moduleName: "Stock",
            action: "StockReserved",
            actorId: null,
            actorType: "System",
            ipAddress: null,
            detailsJson: """{"source":"integration-test"}""",
            correlationId: correlationId);

        await using (var writeContext = new AuditContext(options))
        {
            await writeContext.AuditLogs.AddAsync(entry);
            await writeContext.SaveChangesAsync();
        }

        await using var readContext = new AuditContext(options);
        var persisted = await readContext.AuditLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == entry.Id);

        persisted.ShouldNotBeNull();
        persisted.ModuleName.ShouldBe("Stock");
        persisted.Action.ShouldBe("StockReserved");
        persisted.CorrelationId.ShouldBe(correlationId);
    }

    [Fact]
    public async Task WolverineOutbox_ShouldDeliverIntegrationEventOverRabbitMqAndPersistAuditLog_WhenPublishedWithinEfCoreTransaction()
    {
        var queueName = $"audit-integration-{Guid.NewGuid():N}";

        using var host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((_, cfg) =>
            {
                cfg.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AuditTest:PostgresConnection"] = fixture.PostgresConnectionString
                });
            })
            .ConfigureServices(services =>
            {
                services.AddDbContext<AuditContext>(opts =>
                    opts.UseNpgsql(fixture.PostgresConnectionString));
                services.AddScoped<IAuditContext>(sp => sp.GetRequiredService<AuditContext>());
            })
            .UseWolverine(opts =>
            {
                opts.Discovery.DisableConventionalDiscovery()
                    .IncludeType<StockReservedAuditRelayHandler>();

                opts.UseEntityFrameworkCoreTransactions();
                opts.PersistMessagesWithPostgresql(fixture.PostgresConnectionString, "wolverine_messages");

                opts.UseRabbitMq(new Uri(fixture.RabbitMqConnectionString))
                    .AutoProvision();

                opts.PublishMessage<StockReservedIntegrationEvent>()
                    .ToRabbitQueue(queueName);

                opts.ListenToRabbitQueue(queueName);
            })
            .Build();

        await host.StartAsync();

        try
        {
            using (var schemaScope = host.Services.CreateScope())
            {
                var db = schemaScope.ServiceProvider.GetRequiredService<AuditContext>();
                await EnsureAuditSchemaAsync(db);
            }

            var reservationId = Guid.NewGuid();
            var evt = new StockReservedIntegrationEvent(
                ReservationId: reservationId,
                ProductId: Guid.NewGuid(),
                Quantity: 3,
                ExpiresAtUtc: DateTime.UtcNow.AddMinutes(15),
                TimestampUtc: DateTime.UtcNow);

            using (var publishScope = host.Services.CreateScope())
            {
                var outbox = publishScope.ServiceProvider.GetRequiredService<IDbContextOutbox<AuditContext>>();
                await outbox.PublishAsync(evt);
                await outbox.SaveChangesAndFlushMessagesAsync();
            }

            AuditLogEntry? persisted = null;
            var deadline = DateTime.UtcNow.AddSeconds(20);
            while (DateTime.UtcNow < deadline && persisted is null)
            {
                using var readScope = host.Services.CreateScope();
                var db = readScope.ServiceProvider.GetRequiredService<AuditContext>();
                persisted = await db.AuditLogs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.CorrelationId == reservationId);

                if (persisted is null)
                {
                    await Task.Delay(250);
                }
            }

            persisted.ShouldNotBeNull();
            persisted.ModuleName.ShouldBe("Stock");
            persisted.Action.ShouldBe("StockReserved");
        }
        finally
        {
            await host.StopAsync();
        }
    }

    public sealed class StockReservedAuditRelayHandler(IConfiguration configuration)
    {
        public async Task Handle(StockReservedIntegrationEvent evt, CancellationToken cancellationToken)
        {
            var options = new DbContextOptionsBuilder<AuditContext>()
                .UseNpgsql(configuration["AuditTest:PostgresConnection"]!)
                .Options;

            await using var dbContext = new AuditContext(options);
            await new AuditIntegrationEventConsumers(dbContext).Consume(evt, cancellationToken);
        }
    }
}
