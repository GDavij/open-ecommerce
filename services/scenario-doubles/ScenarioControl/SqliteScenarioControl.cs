using Microsoft.Data.Sqlite;

namespace ScenarioControl;

public interface IScenarioControl
{
    ScenarioDecision Resolve(string service, string? featureFlag, string? environmentName);

    void Set(string service, bool enabled, string scenario);
}

public static class ScenarioControlPaths
{
    public static string DefaultPath =>
        Path.Combine(Path.GetTempPath(), "open-ecommerce-scenario-control.db");
}

public sealed class SqliteScenarioControl : IScenarioControl
{
    private readonly string _path;

    public SqliteScenarioControl(string path)
    {
        _path = path;
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS scenario_controls (
                service TEXT PRIMARY KEY,
                enabled INTEGER NOT NULL,
                scenario TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    public void Set(string service, bool enabled, string scenario)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO scenario_controls (service, enabled, scenario)
            VALUES ($service, $enabled, $scenario)
            ON CONFLICT(service) DO UPDATE SET
                enabled = excluded.enabled,
                scenario = excluded.scenario;
            """;
        command.Parameters.AddWithValue("$service", service);
        command.Parameters.AddWithValue("$enabled", enabled ? 1 : 0);
        command.Parameters.AddWithValue("$scenario", scenario);
        command.ExecuteNonQuery();
    }

    public ScenarioDecision Resolve(string service, string? featureFlag, string? environmentName)
    {
        var (enabled, scenario) = Read(service);
        var flag = string.IsNullOrWhiteSpace(featureFlag)
            ? Environment.GetEnvironmentVariable(ScenarioServices.FlagVariable(service))
            : featureFlag;
        return ScenarioForcing.Resolve(service, enabled, scenario, flag, environmentName);
    }

    private (bool Enabled, string? Scenario) Read(string service)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT enabled, scenario FROM scenario_controls WHERE service = $service";
        command.Parameters.AddWithValue("$service", service);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return (false, null);

        return (reader.GetInt32(0) != 0, reader.GetString(1));
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection($"Data Source={_path}");
        connection.Open();
        return connection;
    }
}
