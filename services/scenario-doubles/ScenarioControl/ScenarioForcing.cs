namespace ScenarioControl;

public sealed record ScenarioDecision(
    string Service,
    bool Forced,
    string Scenario,
    string Source,
    bool Approved,
    string? Reason,
    string? TrackingNumber)
{
    public bool CallsNetwork => false;

    public static ScenarioDecision PassThrough(string service, string source) =>
        new(service, false, "off", source, true, null, null);
}

/// <summary>
/// A feature flag wins over the database row. Forcing is refused outside Development and Testing.
/// </summary>
public static class ScenarioForcing
{
    public static ScenarioDecision Resolve(
        string service,
        bool databaseEnabled,
        string? databaseScenario,
        string? featureFlag,
        string? environmentName)
    {
        if (!IsLocal(environmentName))
            return ScenarioDecision.PassThrough(service, "refused-outside-local");

        if (!string.IsNullOrWhiteSpace(featureFlag))
        {
            if (IsOff(featureFlag))
                return ScenarioDecision.PassThrough(service, "feature-flag");

            return Force(service, Normalize(featureFlag), "feature-flag");
        }

        if (databaseEnabled)
            return Force(service, Normalize(databaseScenario), "database");

        return ScenarioDecision.PassThrough(service, "default");
    }

    public static bool IsLocal(string? environmentName) =>
        string.Equals(environmentName, "Development", StringComparison.OrdinalIgnoreCase)
        || string.Equals(environmentName, "Testing", StringComparison.OrdinalIgnoreCase);

    private static ScenarioDecision Force(string service, string scenario, string source)
    {
        var approved = scenario is "approve" or "dispatch";
        string? tracking = null;
        if (service == ScenarioServices.Logistics && approved)
            tracking = "QA-LOG-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

        var reason = approved ? null : $"Forced by scenario double ({source}): {scenario}";
        return new ScenarioDecision(service, true, scenario, source, approved, reason, tracking);
    }

    private static bool IsOff(string value) =>
        value.Equals("off", StringComparison.OrdinalIgnoreCase)
        || value.Equals("0", StringComparison.OrdinalIgnoreCase)
        || value.Equals("false", StringComparison.OrdinalIgnoreCase);

    private static string Normalize(string? scenario)
    {
        if (string.IsNullOrWhiteSpace(scenario))
            return "approve";

        var value = scenario.Trim().ToLowerInvariant();
        return value switch
        {
            "approve" or "approved" or "ok" or "true" or "1" or "yes" => "approve",
            "dispatch" or "ship" => "dispatch",
            "decline" or "deny" or "denied" => "decline",
            "fail" or "failure" or "error" => "fail",
            "hold" => "hold",
            _ => "decline"
        };
    }
}
