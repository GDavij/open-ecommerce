namespace Core.Modules.Shared.Messaging.Brokers;

/// <summary>
/// Supported message broker infrastructure providers.
/// </summary>
public enum MessageBrokerType
{
    /// <summary>
    /// In-memory mediator loopback (used for local testing and zero-dependency offline runs).
    /// </summary>
    InMemory = 0,

    /// <summary>
    /// RabbitMQ broker with exchange-queue topologies (local container, Podman, or local dev).
    /// </summary>
    RabbitMQ = 1,

    /// <summary>
    /// AWS Serverless SQS Queues &amp; SNS Topics (preferred for production cloud over Amazon MQ).
    /// Fully pay-per-request with zero instance maintenance or idle broker hourly charges.
    /// </summary>
    AmazonSqs = 2,

    /// <summary>
    /// Explicit alias for AWS Serverless SQS + SNS architecture.
    /// </summary>
    AwsSqsSns = 2
}
