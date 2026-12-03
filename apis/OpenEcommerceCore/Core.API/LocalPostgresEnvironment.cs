using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

internal static class LocalPostgresEnvironment
{
    public static void Load()
    {
        var envFile = FindEnvFile();
        if (envFile is null)
            return;

        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var raw in File.ReadAllLines(envFile))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#') || !line.Contains('='))
                continue;

            var parts = line.Split('=', 2);
            var key = parts[0].Trim();
            var isPostgres = key.Contains("POSTGRES", StringComparison.OrdinalIgnoreCase);
            var isOidc = key.StartsWith("OIDC_", StringComparison.OrdinalIgnoreCase);
            if (!isPostgres && !isOidc)
                continue;

            var value = parts[1].Trim().Trim('"').Trim('\'');
            if (key.EndsWith("POSTGRES_DATABASE", StringComparison.OrdinalIgnoreCase))
                value = value.Replace("dev-postgres-db", "localhost");
            values[key] = value;
        }

        foreach (var (key, value) in values)
            SetIfMissing(key, value);

        if (!values.TryGetValue("STOCK_POSTGRES_DATABASE", out var stock))
            return;

        SetIfMissing("ORDERING_POSTGRES_DATABASE", WithDatabase(stock, "ordering_db"));
        SetIfMissing("FINANCE_POSTGRES_DATABASE", WithDatabase(stock, "finance_db"));
        SetIfMissing("SHIPPING_POSTGRES_DATABASE", WithDatabase(stock, "shipping"));
        SetIfMissing("INVOICING_POSTGRES_DATABASE", WithDatabase(stock, "openecommerce_invoicing"));
        SetIfMissing("AUDIT_POSTGRES_DATABASE", WithDatabase(stock, "audit_db"));
        SetIfMissing("CUSTOMERS_POSTGRES_DATABASE", WithDatabase(stock, "customers"));
    }

    private static void SetIfMissing(string key, string value)
    {
        var current = Environment.GetEnvironmentVariable(key);
        var databaseKey = key.EndsWith("POSTGRES_DATABASE", StringComparison.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(current)
            && (!databaseKey || current.Contains("Password=", StringComparison.OrdinalIgnoreCase)))
            return;

        Environment.SetEnvironmentVariable(key, value);
    }

    private static string WithDatabase(string connectionString, string database)
    {
        var parts = connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Where(part => !part.TrimStart().StartsWith("Database=", StringComparison.OrdinalIgnoreCase));
        return string.Join(';', parts) + ";Database=" + database;
    }

    private static string? FindEnvFile()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var env = Path.Combine(dir.FullName, ".env");
            var compose = Path.Combine(dir.FullName, "docker-compose.yml");
            if (File.Exists(env) && File.Exists(compose))
                return env;
        }

        return null;
    }
}
