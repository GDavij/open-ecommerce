using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Queries;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Shared.Domain.Constants;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Invoicing.API.Controllers;

/// <summary>
/// Manages annual Brazilian state tax rate tables (ICMS, Interstate, FECP, PIS, COFINS) and automated synchronization jobs.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.InvoicingManage)]
[ApiController]
[Route("api/invoicing/v1/[controller]")]
public class TaxRatesController : ControllerBase
{
    private readonly IMessageBus _bus;

    public TaxRatesController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Synchronizes or updates the Brazilian state tax rates for a specified fiscal calendar year.
    /// Can be executed on-demand, by scheduled cron jobs, or database maintenance lambdas.
    /// </summary>
    /// <param name="validator">Validator for sync command.</param>
    /// <param name="year">The fiscal year to synchronize (e.g. 2026, 2027). Defaults to current year if omitted.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">State tax rates synchronized successfully.</response>
    /// <response code="400">Invalid fiscal year parameter.</response>
    [HttpPost("sync")]
    public async Task<IActionResult> SyncAnnualRates(
        [FromServices] IValidator<SyncAnnualTaxRatesCommand> validator,
        [FromQuery] int? year,
        CancellationToken cancellationToken)
    {
        var targetYear = year ?? System.DateTime.UtcNow.Year;
        var command = new SyncAnnualTaxRatesCommand(targetYear);

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<IReadOnlyList<StateTaxRateResponse>>(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves active Brazilian state tax rates configured for a given fiscal calendar year.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="year">Optional fiscal year filter (e.g. 2026). Defaults to current year if omitted.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns list of state tax rates for the target fiscal year.</response>
    /// <response code="400">Invalid query parameters.</response>
    [HttpGet]
    public async Task<IActionResult> GetRates(
        [FromServices] IValidator<GetStateTaxRatesQuery> validator,
        [FromQuery] int? year,
        CancellationToken cancellationToken)
    {
        var query = new GetStateTaxRatesQuery(year);
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<IReadOnlyList<StateTaxRateResponse>>(query, cancellationToken);
        return Ok(result);
    }
}
