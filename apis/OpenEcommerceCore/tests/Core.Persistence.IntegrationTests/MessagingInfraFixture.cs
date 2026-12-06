using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;
using Xunit;

namespace Core.Persistence.IntegrationTests;

public sealed class MessagingInfraFixture : IAsyncLifetime
{
    public const string PostgresImage =
        "postgres:17-alpine@sha256:f9cf3e1f0066f0eb0c48707d864f0ac5941e9ff454a072077d97a4d278d07d73";

    public const string RabbitMqImage =
        "rabbitmq:4.4-alpine@sha256:c71e1fed771e837b535e8dc6f54f09b6048190b71e85003d02afc07e6542f0df";

    private static readonly string? ExternalPostgresConnection =
        Environment.GetEnvironmentVariable("INTEGRATION_POSTGRES_CONNECTION");

    private static readonly string? ExternalRabbitMqConnection =
        Environment.GetEnvironmentVariable("INTEGRATION_RABBITMQ_CONNECTION");

    private readonly PostgreSqlContainer? _postgres = string.IsNullOrWhiteSpace(ExternalPostgresConnection)
        ? new PostgreSqlBuilder(PostgresImage).Build()
        : null;

    private readonly RabbitMqContainer? _rabbitMq = string.IsNullOrWhiteSpace(ExternalRabbitMqConnection)
        ? new RabbitMqBuilder(RabbitMqImage).Build()
        : null;

    public string PostgresConnectionString => ExternalPostgresConnection ?? _postgres!.GetConnectionString();
    public string RabbitMqConnectionString => ExternalRabbitMqConnection ?? _rabbitMq!.GetConnectionString();

    public Task InitializeAsync()
    {
        var tasks = new List<Task>(2);
        if (_postgres is not null) tasks.Add(_postgres.StartAsync());
        if (_rabbitMq is not null) tasks.Add(_rabbitMq.StartAsync());
        return Task.WhenAll(tasks);
    }

    public async Task DisposeAsync()
    {
        if (_rabbitMq is not null) await _rabbitMq.DisposeAsync();
        if (_postgres is not null) await _postgres.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class MessagingInfraCollection : ICollectionFixture<MessagingInfraFixture>
{
    public const string Name = "MessagingInfra";
}
