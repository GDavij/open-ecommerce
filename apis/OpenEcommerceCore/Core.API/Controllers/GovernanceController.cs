using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.SetCustomerStatus;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.GetCustomerById;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.SearchCustomers;
using Core.Modules.Customers.Domain.Enums;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.UpdateGovernanceCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;
using Core.Modules.Shipping.Domain.Contracts.Http.Queries;
using Core.Modules.UserAccess.Domain.Contracts.Http.Governance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.API.Controllers;

/// <summary>
/// Administrative governance endpoints for collaborators, branches/hubs, and customer registrations.
/// Dispatches strictly via Wolverine mediator to preserve bounded-context isolation (OE-ARCH-001).
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.PlatformOperate)]
[ApiController]
[Route("api/system/v1/[controller]")]
public class GovernanceController : ControllerBase
{
    private readonly IMessageBus _bus;

    public GovernanceController(IMessageBus bus)
    {
        _bus = bus;
    }

    // --- Collaborators Governance (HumanResources + UserAccess via Wolverine) ---

    [HttpGet("collaborators")]
    public async Task<IActionResult> ListCollaborators(
        [FromQuery] string? searchTerm,
        [FromQuery] bool? isDeleted,
        CancellationToken cancellationToken)
    {
        var result = await _bus.InvokeAsync<List<SearchCollaboratorsQueryResponse>>(
            new SearchCollaboratorsQuery(null, isDeleted, searchTerm ?? string.Empty),
            cancellationToken);
        return Ok(result);
    }

    [HttpPut("collaborators/{id:guid}")]
    public async Task<IActionResult> UpdateCollaborator(
        [FromRoute] Guid id,
        [FromBody] GovernanceUpdateCollaboratorRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _bus.InvokeAsync<SearchCollaboratorsQueryResponse?>(
            new UpdateGovernanceCollaboratorCommand(
                id,
                request.FirstName,
                request.LastName,
                request.Description,
                request.Age,
                request.Email,
                request.Phone),
            cancellationToken);

        if (updated is null)
            return NotFound(new { message = $"Collaborator '{id}' was not found." });

        if (!string.IsNullOrWhiteSpace(request.Role) || request.Sectors is not null)
        {
            try
            {
                await _bus.InvokeAsync<UserAccountSummaryResponse?>(
                    new UpdateCollaboratorAccessByModuleIdCommand(id, request.Role, request.Sectors),
                    cancellationToken);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        return Ok(updated);
    }

    [HttpPost("collaborators/{id:guid}/status")]
    public async Task<IActionResult> SetCollaboratorStatus(
        [FromRoute] Guid id,
        [FromBody] GovernanceStatusRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _bus.InvokeAsync<UserAccountSummaryResponse?>(
            new SetCollaboratorActiveByModuleIdCommand(id, request.Active),
            cancellationToken);

        if (updated is null)
            return NotFound(new { message = $"Collaborator access account for '{id}' was not found." });

        return Ok(updated);
    }

    // --- Branches / Hubs Governance (Shipping via Wolverine) ---

    [HttpGet("hubs")]
    public async Task<IActionResult> ListHubs(
        [FromQuery] string? type,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var hubs = await _bus.InvokeAsync<IReadOnlyList<LogisticsHubResponse>>(
            new ListLogisticsHubsQuery(type, status),
            cancellationToken);
        return Ok(hubs);
    }

    [HttpPost("hubs")]
    public async Task<IActionResult> CreateHub(
        [FromBody] CreateLogisticsHubRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Hub Code and Name are required." });

        var created = await _bus.InvokeAsync<LogisticsHubResponse>(
            new CreateLogisticsHubCommand(request),
            cancellationToken);
        return Created($"/api/system/v1/Governance/hubs/{created.Id}", created);
    }

    [HttpPut("hubs/{id:guid}")]
    public async Task<IActionResult> UpdateHub(
        [FromRoute] Guid id,
        [FromBody] UpdateLogisticsHubDetailsRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _bus.InvokeAsync<LogisticsHubResponse?>(
            new UpdateLogisticsHubDetailsCommand(id, request),
            cancellationToken);

        if (updated is null)
            return NotFound(new { message = $"Logistics hub '{id}' was not found." });

        return Ok(updated);
    }

    [HttpPost("hubs/{id:guid}/status")]
    public async Task<IActionResult> SetHubStatus(
        [FromRoute] Guid id,
        [FromBody] GovernanceHubStatusRequest request,
        CancellationToken cancellationToken)
    {
        var nextStatus = string.IsNullOrWhiteSpace(request.Status)
            ? (request.Active ? "Active" : "Inactive")
            : request.Status.Trim();

        var updated = await _bus.InvokeAsync<LogisticsHubResponse?>(
            new SetLogisticsHubStatusCommand(id, nextStatus),
            cancellationToken);

        if (updated is null)
            return NotFound(new { message = $"Logistics hub '{id}' was not found." });

        return Ok(updated);
    }

    // --- Customer Registration Governance (Customers via Wolverine) ---

    [HttpGet("customers")]
    public async Task<IActionResult> ListCustomers(
        [FromQuery] CustomerSegment? segment,
        [FromQuery] string? searchTerm,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var results = await _bus.InvokeAsync<PaginatedList<CustomerSummaryResponse>>(
            new SearchCustomersQuery
            {
                Segment = segment,
                SearchTerm = searchTerm,
                Page = page,
                PageSize = pageSize
            },
            cancellationToken);
        return Ok(results);
    }

    [HttpGet("customers/{id:guid}")]
    public async Task<IActionResult> GetCustomerById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var customer = await _bus.InvokeAsync<CustomerDetailResponse?>(
            new GetCustomerByIdQuery { CustomerId = id },
            cancellationToken);

        if (customer is null)
            return NotFound(new { message = $"Customer '{id}' was not found." });

        return Ok(customer);
    }

    [HttpPost("customers/{id:guid}/status")]
    public async Task<IActionResult> SetCustomerStatus(
        [FromRoute] Guid id,
        [FromBody] GovernanceStatusRequest request,
        CancellationToken cancellationToken)
    {
        var nextStatus = request.Active ? CustomerStatus.Active : CustomerStatus.Inactive;
        var updated = await _bus.InvokeAsync<CustomerSummaryResponse?>(
            new SetCustomerStatusCommand(id, nextStatus),
            cancellationToken);

        if (updated is null)
            return NotFound(new { message = $"Customer '{id}' was not found." });

        return Ok(updated);
    }
}

public record GovernanceStatusRequest(bool Active);

public record GovernanceHubStatusRequest(bool Active, string? Status = null);

public record GovernanceUpdateCollaboratorRequest(
    string? FirstName,
    string? LastName,
    string? Description,
    int? Age,
    string? Email,
    string? Phone,
    string? Role,
    List<ECollaboratorSector>? Sectors);
