using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Domain.Contracts.Http;
using Core.Modules.Finance.Domain.Contracts.Http.Models;
using Core.Modules.Shared.Domain.Constants;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Finance.API.Controllers;

/// <summary>
/// Monitors department financial budgets, committed procurement spend, and remaining allocation caps.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.FinanceAuthorize)]
[ApiController]
[Route("api/finance/v1/[controller]")]
public class FinanceBudgetsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public FinanceBudgetsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Retrieves current budget allocation, committed expenditures, and remaining funds for a sector.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="sector">Department sector name (e.g. StockProcurement).</param>
    /// <param name="year">Budget year (0 for current year).</param>
    /// <param name="month">Budget month (0 for current month).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Budget financial summary returned.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    public async Task<IActionResult> GetBudget(
        [FromServices] AbstractValidator<GetBudgetQuery> validator,
        [FromQuery] string sector = "StockProcurement",
        [FromQuery] int year = 0,
        [FromQuery] int month = 0,
        CancellationToken cancellationToken = default)
    {
        var query = new GetBudgetQuery { Sector = sector, Year = year, Month = month };
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<BudgetResponse>(query, cancellationToken);
        return Ok(result);
    }
}
