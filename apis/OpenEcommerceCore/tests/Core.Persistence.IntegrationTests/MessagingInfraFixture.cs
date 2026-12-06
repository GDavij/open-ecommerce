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

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder(PostgresImage).Build();
    private readonly RabbitMqContainer _rabbitMq = new RabbitMqBuilder(RabbitMqImage).Build();

    public string PostgresConnectionString => _postgres.GetConnectionString();
    public string RabbitMqConnectionString => _rabbitMq.GetConnectionString();

    public Task InitializeAsync() => Task.WhenAll(_postgres.StartAsync(), _rabbitMq.StartAsync());

    public async Task DisposeAsync()
    {
        await _rabbitMq.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class MessagingInfraCollection : ICollectionFixture<MessagingInfraFixture>
{
    public const string Name = "MessagingInfra";
}
