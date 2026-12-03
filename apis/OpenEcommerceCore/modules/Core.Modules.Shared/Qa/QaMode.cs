using System;

namespace Core.Modules.Shared.Qa;

/// <summary>
/// Local switch for integrations that have no real endpoint.
/// Production never enables it, even when the variable or header is set.
/// </summary>
public static class QaMode
{
    public const string Variable = "OPEN_ECOMMERCE_QA_MODE";
    public const string HeaderName = "X-Open-Ecommerce-QA";
    public const string SimulatedSefazProtocol = "QA-NOT-A-SEFAZ-PROTOCOL";
    public const string SimulatedNfseProtocol = "QA-NOT-AN-NFSE";

    public static bool IsEnabled(string? environmentName, string? requestOverride)
    {
        if (!IsLocalEnvironment(environmentName))
            return false;

        if (!string.IsNullOrWhiteSpace(requestOverride))
            return IsTruthy(requestOverride);

        return IsTruthy(Environment.GetEnvironmentVariable(Variable));
    }

    public static bool IsTruthy(string? value) =>
        value != null && (
            value.Equals("1", StringComparison.OrdinalIgnoreCase)
            || value.Equals("true", StringComparison.OrdinalIgnoreCase)
            || value.Equals("yes", StringComparison.OrdinalIgnoreCase));

    private static bool IsLocalEnvironment(string? environmentName) =>
        string.Equals(environmentName, "Development", StringComparison.OrdinalIgnoreCase)
        || string.Equals(environmentName, "Testing", StringComparison.OrdinalIgnoreCase);
}
