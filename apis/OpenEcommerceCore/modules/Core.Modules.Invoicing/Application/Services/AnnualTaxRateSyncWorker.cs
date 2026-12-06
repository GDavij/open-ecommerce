using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace Core.Modules.Invoicing.Application.Services;

/// <summary>
/// Hosted background job executing annual synchronization of Brazilian state tax rates.
/// Can also be triggered on-demand via the TaxRates API controller.
/// </summary>
public sealed class AnnualTaxRateSyncWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AnnualTaxRateSyncWorker> _logger;

    public AnnualTaxRateSyncWorker(IServiceProvider serviceProvider, ILogger<AnnualTaxRateSyncWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("AnnualTaxRateSyncWorker starting initial tax rate verification.");

        try
        {
            using var scope = _serviceProvider.CreateScope();
            var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var currentYear = DateTime.UtcNow.Year;

            _logger.LogInformation("Ensuring state tax rates are synchronized for fiscal year {Year}.", currentYear);
            await bus.InvokeAsync<IReadOnlyList<Domain.Models.StateTaxRateResponse>>(
                new SyncAnnualTaxRatesCommand(currentYear), stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not automatically synchronize annual state tax rates during startup.");
        }
    }
}
