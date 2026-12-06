using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Customers = Core.Modules.Customers.DependencyInjection;
using Stock = Core.Modules.Stock.DependencyInjection;

var runId = Environment.GetEnvironmentVariable("OE_ACCEPTANCE_RUN_ID");
if (string.IsNullOrWhiteSpace(runId))
    throw new InvalidOperationException("A disposable acceptance run identifier is required.");

var services = new ServiceCollection();
services.AddLogging();
Stock.RegisterStockModule(services);
Customers.RegisterCustomersModule(services);
using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();

var modules = new[]
{
    (typeof(Stock), "Core.Modules.Stock.Infrastructure.Persistence.IStockContext", "oe_stock"),
    (typeof(Customers), "Core.Modules.Customers.Infrastructure.Persistence.ICustomersContext", "oe_customers")
};

foreach (var (registration, contractName, database) in modules)
{
    var contract = registration.Assembly.GetType(contractName, throwOnError: true)!;
    var context = (DbContext)scope.ServiceProvider.GetRequiredService(contract);
    var target = new NpgsqlConnectionStringBuilder(context.Database.GetConnectionString());
    if (target.Host != "127.0.0.1" || target.Port != 5432 ||
        target.Database != database || target.Username != "oe_acceptance")
        throw new InvalidOperationException($"The {database} connection is outside the disposable pod.");

    await using var connection = new NpgsqlConnection(target.ConnectionString);
    await connection.OpenAsync();
    await using var transaction = await connection.BeginTransactionAsync();

    await using var guard = new NpgsqlCommand("""
        SELECT pg_advisory_xact_lock(hashtext('oe_acceptance_schema'));
        """, connection, transaction);
    await guard.ExecuteNonQueryAsync();
    guard.CommandText = "SELECT run_id FROM oe_acceptance_guard.run";
    if (!string.Equals(await guard.ExecuteScalarAsync() as string, runId, StringComparison.Ordinal))
        throw new InvalidOperationException($"The {database} database does not belong to the current run.");

    guard.CommandText = """
        SELECT count(*)
        FROM pg_tables
        WHERE schemaname NOT IN ('pg_catalog', 'information_schema', 'oe_acceptance_guard')
        """;
    if (await guard.ExecuteScalarAsync() is not 0L)
        throw new InvalidOperationException($"The {database} database already contains tables.");

    await using var schema = new NpgsqlCommand(context.Database.GenerateCreateScript(), connection, transaction);
    await schema.ExecuteNonQueryAsync();
    await transaction.CommitAsync();
    Console.WriteLine($"{database}: initial schema created from the EF model.");
}
