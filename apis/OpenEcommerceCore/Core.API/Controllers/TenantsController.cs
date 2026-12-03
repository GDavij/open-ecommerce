using System;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.MultiTenancy;
using Core.Modules.Shared.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.API.Controllers;

/// <summary>
/// Platform multi-tenancy management endpoints for listing, selecting, creating, updating, and suspending workspaces.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/system/v1/[controller]")]
public class TenantsController : ControllerBase
{
    private readonly ISaasPlatformService _saas;

    public TenantsController(ISaasPlatformService saas)
    {
        _saas = saas;
    }

    [HttpGet]
    [Authorize(Policy = AuthPolicies.PlatformOperate)]
    public IActionResult ListTenants() => Ok(_saas.GetTenants());

    [HttpGet("current")]
    [Authorize(Policy = AuthPolicies.TenantContext)]
    public IActionResult GetCurrentTenant() => Ok(_saas.GetCurrentTenant());

    [HttpPost("{id}/select")]
    [Authorize(Policy = AuthPolicies.PlatformOperate)]
    public IActionResult SelectTenant([FromRoute] string id) => Ok(_saas.SwitchTenant(id));

    [HttpPost]
    [Authorize(Policy = AuthPolicies.PlatformOperate)]
    public IActionResult CreateTenant([FromBody] CreateTenantRequest req)
    {
        try
        {
            var created = _saas.CreateTenant(
                req.Name,
                req.Slug,
                req.PlanTier,
                req.CustomDomain,
                req.ContactEmail ?? string.Empty);
            return Created($"/api/system/v1/Tenants/{created.Id}", created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Policy = AuthPolicies.PlatformOperate)]
    public IActionResult UpdateTenant([FromRoute] string id, [FromBody] UpdateTenantRequest req)
    {
        try
        {
            var updated = _saas.UpdateTenant(
                id,
                req.Name,
                req.CustomDomain,
                req.ContactEmail ?? string.Empty,
                req.PlanTier);
            return updated is null
                ? NotFound(new { message = $"Workspace '{id}' was not found." })
                : Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/status")]
    [Authorize(Policy = AuthPolicies.PlatformOperate)]
    public IActionResult SetTenantStatus([FromRoute] string id, [FromBody] SetTenantStatusRequest req)
    {
        var updated = _saas.SetTenantStatus(id, req.Status);
        return updated is null
            ? NotFound(new { message = $"Workspace '{id}' was not found." })
            : Ok(updated);
    }
}
