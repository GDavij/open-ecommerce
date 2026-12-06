using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.UserAccess.Domain.Contracts.Http.Governance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.UserAccess.API.Controllers;

/// <summary>
/// Administrative governance endpoints for listing user accounts, assigning roles/sectors, and activating or deactivating accounts.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.PlatformOperate)]
[ApiController]
[Route("api/user-access/v1/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public AccountsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Lists staff and client user accounts for administrative governance.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ListAccounts(
        [FromQuery] string? accountType,
        [FromQuery] bool? activeOnly,
        [FromQuery] string? searchTerm,
        CancellationToken cancellationToken)
    {
        var accounts = await _bus.InvokeAsync<IReadOnlyList<UserAccountSummaryResponse>>(
            new ListUserAccountsQuery(accountType, activeOnly, searchTerm),
            cancellationToken);
        return Ok(accounts);
    }

    /// <summary>
    /// Updates the assigned workspace role and optional sectors for a staff account.
    /// </summary>
    [HttpPut("{id:guid}/role")]
    public async Task<IActionResult> UpdateAccountRole(
        [FromRoute] Guid id,
        [FromBody] UpdateAccountRoleRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _bus.InvokeAsync<UserAccountSummaryResponse?>(
                new UpdateAccountRoleCommand(id, request.Role, request.Sectors),
                cancellationToken);

            if (updated is null)
                return NotFound(new { message = $"Staff account '{id}' was not found." });

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Activates or deactivates a staff or client user account.
    /// </summary>
    [HttpPost("{id:guid}/status")]
    public async Task<IActionResult> SetAccountStatus(
        [FromRoute] Guid id,
        [FromBody] SetAccountActiveRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _bus.InvokeAsync<UserAccountSummaryResponse?>(
            new SetAccountActiveCommand(id, request.Active),
            cancellationToken);

        if (updated is null)
            return NotFound(new { message = $"Account '{id}' was not found." });

        return Ok(updated);
    }
}
