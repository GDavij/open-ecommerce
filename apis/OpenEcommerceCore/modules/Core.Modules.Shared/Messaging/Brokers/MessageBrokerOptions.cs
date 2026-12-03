namespace Core.Modules.Shared.Messaging.Brokers;

/// <summary>
/// Configuration options for distributed message brokers across cloud and local runtimes.
/// </summary>
public sealed class MessageBrokerOptions
{
    public const string SectionName = "MessageBroker";

    /// <summary>
    /// The active broker provider.
    /// </summary>
    public MessageBrokerType Provider { get; set; } = MessageBrokerType.InMemory;

    /// <summary>
    /// Connection string for RabbitMQ (e.g. amqp://guest:guest@localhost:5672).
    /// </summary>
    public string? RabbitMqConnectionString { get; set; }

    /// <summary>
    /// Target AWS Region for Amazon SQS (e.g. us-east-1, sa-east-1).
    /// </summary>
    public string? AwsRegion { get; set; }

    /// <summary>
    /// Optional SQS queue naming prefix (e.g. open-ecommerce-dev).
    /// </summary>
    public string? AwsSqsPrefix { get; set; }

    /// <summary>
    /// Optional LocalStack port for offline SQS emulation (default 4566).
    /// </summary>
    public int? LocalStackPort { get; set; }

    /// <summary>
    /// Custom AWS service URL endpoint (e.g. for LocalStack or Moto emulation: http://localhost:4566 or http://localstack:4566).
    /// </summary>
    public string? AwsServiceUrl { get; set; }

    /// <summary>
    /// Whether to automatically provision queues and subscriptions on startup.
    /// </summary>
    public bool AutoProvision { get; set; } = true;
}
