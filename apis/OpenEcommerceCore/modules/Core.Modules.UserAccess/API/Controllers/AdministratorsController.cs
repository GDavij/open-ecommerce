using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.UserAccess.API.Decorators.Authentication;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.CreateAdministrator;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.DeleteAdministrator;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.UpdateAdministrator;
using Core.Modules.UserAccess.Domain.Contracts.Http.Queries.Administrators.ListAdministrators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.UserAccess.API.Controllers;

/// <summary>
/// Manages root system administrator identities, privileges, credentials, and access control.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/user-access/v1/[controller]")]
public class AdministratorsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public AdministratorsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Creates a new root system administrator account.
    /// </summary>
    /// <param name="validator">Validator for administrator creation command.</param>
    /// <param name="requestSchema">Administrator creation payload.</param>
    /// <param name="authorization">Authorization header token.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Administrator account successfully created.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromServices] AbstractValidator<CreateAdministratorCommand> validator, [FromBody] PartialCreateAdministratorCommand requestSchema, [FromHeader] string? authorization, CancellationToken cancellationToken)
    {
        var command = new CreateAdministratorCommand
        {
            Email = requestSchema.Email,
            Password = requestSchema.Password,
            Authorization = authorization 
        };
        
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<CreationResult>(command, cancellationToken);
        return StatusCode((int)result.Code, result);
    }
    
    /// <summary>
    /// Lists all system administrator accounts with pagination.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="query">Pagination options.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of system administrators.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [IsAuthenticated]
    public async Task<IActionResult> List([FromServices] AbstractValidator<ListAdministratorsQuery> validator, [FromQuery] ListAdministratorsQuery query, CancellationToken cancellationToken)
    {
        var validationResults = validator.Validate(query);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        var result = await _bus.InvokeAsync<SearchResult<PaginatedList<ListAdministratorsQueryResponse>>>(query, cancellationToken);
        return StatusCode((int)result.Code, result);
    }

    /// <summary>
    /// Updates administrator email or password credentials.
    /// </summary>
    /// <param name="validator">Validator for update command.</param>
    /// <param name="requestCommand">Updated administrator fields.</param>
    /// <param name="id">The administrator unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Administrator successfully updated.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPut("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> Update([FromServices] AbstractValidator<UpdateAdministratorCommand> validator, [FromBody] PartialUpdateAdministratorCommand requestCommand, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new UpdateAdministratorCommand
        {
            Id = id,
            Email = requestCommand.Email,
            Password = requestCommand.Password
        };

        var validationResults = validator.Validate(command);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        var result = await _bus.InvokeAsync<UpdateResult>(command, cancellationToken);
        return StatusCode((int)result.Code, result);
    }

    /// <summary>
    /// Deletes a system administrator account.
    /// </summary>
    /// <param name="validator">Validator for delete command.</param>
    /// <param name="id">The administrator unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Administrator deleted successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> Delete([FromServices] AbstractValidator<DeleteAdministratorCommand> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteAdministratorCommand(id);

        var validationResults = validator.Validate(command);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        var result = await _bus.InvokeAsync<DeleteResult>(command, cancellationToken);
        return StatusCode((int)result.Code, result);
    }
}
