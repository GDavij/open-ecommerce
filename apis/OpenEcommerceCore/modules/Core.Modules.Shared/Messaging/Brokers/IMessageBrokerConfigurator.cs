namespace Core.Modules.Shared.Messaging.Brokers;

/// <summary>
/// Abstraction for determining and resolving message broker configuration across environments.
/// </summary>
public interface IMessageBrokerConfigurator
{
    /// <summary>
    /// Resolves the current broker options based on environment variables and application configuration.
    /// </summary>
    MessageBrokerOptions ResolveOptions();
}
