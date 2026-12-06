namespace Core.Modules.Shared.Observability;

/// <summary>
/// Configuration for AWS CloudWatch Logging and AWS X-Ray distributed tracing.
/// Equivalent to Azure Application Insights on AWS.
/// </summary>
public sealed class AwsObservabilityOptions
{
    public const string SectionName = "AWS:Observability";

    /// <summary>
    /// Whether AWS CloudWatch and X-Ray observability are enabled.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// AWS Region for CloudWatch and X-Ray (e.g. us-east-1, sa-east-1).
    /// </summary>
    public string Region { get; set; } = "us-east-1";

    /// <summary>
    /// CloudWatch Log Group for structured application logs.
    /// </summary>
    public string LogGroup { get; set; } = "/aws/ecs/open-ecommerce-core-api";

    /// <summary>
    /// Log stream prefix for container instances.
    /// </summary>
    public string LogStreamPrefix { get; set; } = "api";

    /// <summary>
    /// Whether to generate AWS X-Ray compliant trace IDs (timestamp + random hex) for APM tracing.
    /// </summary>
    public bool EnableXRayTraceId { get; set; } = true;

    /// <summary>
    /// Whether to detect AWS ECS Fargate container metadata (task ARN, cluster, container ID).
    /// </summary>
    public bool EnableEcsResourceDetector { get; set; } = true;

    /// <summary>
    /// Optional OTLP exporter endpoint for AWS OpenTelemetry Collector / ADOT (e.g. http://localhost:4317).
    /// </summary>
    public string? OtlpEndpoint { get; set; }
}
