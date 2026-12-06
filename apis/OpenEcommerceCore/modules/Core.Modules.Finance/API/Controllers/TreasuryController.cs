using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Application;
using Core.Modules.Shared.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Finance.API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.FinanceAuthorize)]
[ApiController]
[Route("api/finance/v1")]
public class TreasuryController : ControllerBase
{
    private readonly IMessageBus _bus;

    public TreasuryController(IMessageBus bus)
    {
        _bus = bus;
    }

    [HttpGet("Treasury")]
    public async Task<IActionResult> GetTreasury(CancellationToken cancellationToken)
    {
        var projection = await _bus.InvokeAsync<TreasuryProjectionResponse>(new GetTreasuryProjectionQuery(), cancellationToken);
        return Ok(projection);
    }

    [HttpGet("TaxGuides")]
    public async Task<IActionResult> ListTaxGuides(CancellationToken cancellationToken)
    {
        var guides = await _bus.InvokeAsync<IReadOnlyList<TaxGuideResponse>>(new ListTaxGuidesQuery(), cancellationToken);
        return Ok(guides);
    }

    public record OpenTaxGuideRequest(string TaxType, string Description, decimal Amount, DateTime? DueDate);

    [HttpPost("TaxGuides")]
    public async Task<IActionResult> OpenTaxGuide([FromBody] OpenTaxGuideRequest request, CancellationToken cancellationToken)
    {
        var guide = await _bus.InvokeAsync<TaxGuideResponse>(
            new OpenTaxGuideCommand(request.TaxType, request.Description, request.Amount, request.DueDate),
            cancellationToken);
        return Ok(guide);
    }

    [HttpPost("TaxGuides/{id:guid}/settle")]
    public async Task<IActionResult> SettleTaxGuide(Guid id, CancellationToken cancellationToken)
    {
        var guide = await _bus.InvokeAsync<TaxGuideResponse?>(new SettleTaxGuideCommand(id), cancellationToken);
        if (guide == null)
            return NotFound();
        return Ok(guide);
    }
}
