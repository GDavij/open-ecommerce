namespace Core.Modules.Shared.Observability;

/// <summary>
/// Evaluates runtime environment and resolves AWS observability settings.
/// </summary>
public static class AwsObservabilityConfigurator
{
    public static AwsObservabilityOptions Resolve()
    {
        var options = new AwsObservabilityOptions();

        var explicitEnabled = Environment.GetEnvironmentVariable("ENABLE_AWS_OBSERVABILITY");
        var awsRegion = Environment.GetEnvironmentVariable("AWS_REGION") 
                        ?? Environment.GetEnvironmentVariable("AWS_DEFAULT_REGION");
        var logGroup = Environment.GetEnvironmentVariable("AWS_CLOUDWATCH_LOG_GROUP");
        var otlpEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT");

        var isAwsRuntime = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("AWS_EXECUTION_ENV"))
                           || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI"))
                           || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI_V4"));

        if (!string.IsNullOrWhiteSpace(explicitEnabled))
        {
            options.Enabled = bool.TryParse(explicitEnabled, out var enabled) && enabled;
        }
        else
        {
            // Auto-enable if explicitly running inside AWS ECS or if CloudWatch log group is declared
            options.Enabled = isAwsRuntime || !string.IsNullOrWhiteSpace(logGroup);
        }

        if (!string.IsNullOrWhiteSpace(awsRegion))
        {
            options.Region = awsRegion;
        }

        if (!string.IsNullOrWhiteSpace(logGroup))
        {
            options.LogGroup = logGroup;
        }

        options.OtlpEndpoint = otlpEndpoint;

        return options;
    }
}
