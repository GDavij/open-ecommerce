namespace Core.Modules.Shared.Messaging.Brokers;

/// <summary>
/// Default implementation of message broker configuration resolution.
/// Inspects environment variables and cloud runtime metadata to configure the appropriate transport.
/// Supports local AWS emulation via LocalStack / Moto as well as live AWS cloud and RabbitMQ.
/// </summary>
public sealed class MessageBrokerConfigurator : IMessageBrokerConfigurator
{
    public MessageBrokerOptions ResolveOptions()
    {
        var options = new MessageBrokerOptions();

        var explicitProvider = Environment.GetEnvironmentVariable("MESSAGE_BROKER_PROVIDER");
        var rabbitConnStr = Environment.GetEnvironmentVariable("RABBITMQ_CORE_CONNECTION_STR");
        var awsRegion = Environment.GetEnvironmentVariable("AWS_REGION") 
                        ?? Environment.GetEnvironmentVariable("AWS_DEFAULT_REGION")
                        ?? "us-east-1";
        var awsSqsPrefix = Environment.GetEnvironmentVariable("AWS_SQS_PREFIX");
        var localStackPortStr = Environment.GetEnvironmentVariable("AWS_LOCALSTACK_PORT");
        var awsServiceUrl = Environment.GetEnvironmentVariable("AWS_ENDPOINT_URL")
                            ?? Environment.GetEnvironmentVariable("AWS_SERVICE_URL")
                            ?? Environment.GetEnvironmentVariable("LOCALSTACK_URL");

        options.RabbitMqConnectionString = rabbitConnStr;
        options.AwsRegion = awsRegion;
        options.AwsSqsPrefix = awsSqsPrefix;
        options.AwsServiceUrl = awsServiceUrl;

        if (int.TryParse(localStackPortStr, out var localStackPort))
        {
            options.LocalStackPort = localStackPort;
        }
        else if (!string.IsNullOrWhiteSpace(awsServiceUrl) && Uri.TryCreate(awsServiceUrl, UriKind.Absolute, out var uri))
        {
            if (uri.Port > 0)
            {
                options.LocalStackPort = uri.Port;
            }
        }

        if (!string.IsNullOrWhiteSpace(explicitProvider))
        {
            if (Enum.TryParse<MessageBrokerType>(explicitProvider, ignoreCase: true, out var parsed))
            {
                options.Provider = parsed;
                return options;
            }
        }

        // Automatic runtime detection:
        // If AWS service URL (LocalStack/AWS) is provided, prioritize AmazonSqs
        if (!string.IsNullOrWhiteSpace(awsServiceUrl))
        {
            options.Provider = MessageBrokerType.AmazonSqs;
            return options;
        }

        // If AWS runtime indicators are present (ECS metadata, execution env) without RabbitMQ, choose AmazonSqs
        var isAwsRuntime = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("AWS_EXECUTION_ENV"))
                           || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI"))
                           || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI_V4"));

        if (isAwsRuntime && string.IsNullOrWhiteSpace(rabbitConnStr))
        {
            options.Provider = MessageBrokerType.AmazonSqs;
        }
        else if (!string.IsNullOrWhiteSpace(rabbitConnStr))
        {
            options.Provider = MessageBrokerType.RabbitMQ;
        }
        else
        {
            options.Provider = MessageBrokerType.InMemory;
        }

        return options;
    }
}
