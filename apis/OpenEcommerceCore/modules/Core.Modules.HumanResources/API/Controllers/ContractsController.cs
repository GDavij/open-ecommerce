using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.HumanResources.API.Decorators.Authentication;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.AddContracts;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.AddWorkHourToContributionYear;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.BreakContract;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.DeleteContract;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.RemoveWorkHourFromContributionYear;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Contracts.GetContract;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Contracts.SearchContracts;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using FluentValidation;
using Wolverine;
using Microsoft.AspNetCore.Mvc;

namespace Core.Modules.HumanResources.API.Controllers;

/// <summary>
/// Manages staff employment contracts, legal terms, termination breaks, and yearly contribution work hours.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/human-resources/v1/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public ContractsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Searches employment contracts with pagination.
    /// </summary>
    /// <param name="validator">Validator for search query parameters.</param>
    /// <param name="query">Contract search criteria and pagination options.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of employment contracts.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [IsAuthenticated]
    public async Task<IActionResult> SearchContracts([FromServices] AbstractValidator<SearchContractsQuery> validator, [FromQuery] SearchContractsQuery query, CancellationToken cancellationToken)
    {
        var validationResults = validator.Validate(query);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        return Ok(await _bus.InvokeAsync<PaginatedList<SearchContractsQueryResponse>>(query, cancellationToken));
    }

    /// <summary>
    /// Retrieves a single employment contract by unique identifier.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The contract unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Employment contract details returned.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> GetContract([FromServices] AbstractValidator<GetContractQuery> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetContractQuery(id);
        var validationResults = validator.Validate(query);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        return Ok(await _bus.InvokeAsync<GetContractQueryResponse>(query, cancellationToken));
    }
    
    /// <summary>
    /// Breaks and terminates an active employment contract with formal reason.
    /// </summary>
    /// <param name="validator">Validator for break command.</param>
    /// <param name="id">The contract unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Contract broken successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPatch("break/{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> BreakContract([FromServices] AbstractValidator<BreakContractCommand> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new BreakContractCommand(id);
        
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        await _bus.InvokeAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Registers a new formal employment contract for a staff collaborator.
    /// </summary>
    /// <param name="validator">Validator for contract creation command.</param>
    /// <param name="command">Contract creation payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Contract successfully registered.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    [IsAuthenticated]
    public async Task<IActionResult> AddContracts([FromServices] AbstractValidator<AddContractsCommand> validator, [FromBody] AddContractsCommand command, CancellationToken cancellationToken)
    {
        var validationResults = validator.Validate(command);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        return Ok(await _bus.InvokeAsync<AddContractsCommandResponse>(command, cancellationToken));
    }
    
    /// <summary>
    /// Adds registered work hours to an employee's annual contribution record under a contract.
    /// </summary>
    /// <param name="validator">Validator for work hours command.</param>
    /// <param name="id">The contract unique identifier.</param>
    /// <param name="workHour">Work hour schema including date, hours worked, and overtime.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Work hour record added successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{id}/work-hours")]
    [IsAuthenticated]
    public async Task<IActionResult> AddWorkHourToContributionYear([FromServices] AbstractValidator<AddWorkHourToContributionYearCommand> validator, [FromRoute] Guid id, [FromBody] AddWorkHourToContributionYearCommand.WorkHourRequestSchema workHour, CancellationToken cancellationToken)
    {
        var command = new AddWorkHourToContributionYearCommand
        {
            ContractId = id,
            WorkHour = workHour
        };
        
        var validationResults = validator.Validate(command);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        return Ok(await _bus.InvokeAsync<AddWorkHourToContributionYearCommandResponse>(command, cancellationToken));
    }

    /// <summary>
    /// Removes a recorded work hour entry from an employee's annual contribution record.
    /// </summary>
    /// <param name="validator">Validator for work hour removal.</param>
    /// <param name="id">The work hour entry unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Work hour entry successfully removed.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete("work-hours/{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> RemoveWorkHourFromContributionYear([FromServices] AbstractValidator<RemoveWorkHourFromContributionYearCommand> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new RemoveWorkHourFromContributionYearCommand(id);
        var validationResults = validator.Validate(command);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        await _bus.InvokeAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Deletes an employment contract record.
    /// </summary>
    /// <param name="validator">Validator for delete command.</param>
    /// <param name="id">The contract unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Contract deleted successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> DeleteContract([FromServices] AbstractValidator<DeleteContractCommand> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteContractCommand(id);
        var validationResults = validator.Validate(command);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        await _bus.InvokeAsync(command, cancellationToken);
        return Ok();
    }
}
