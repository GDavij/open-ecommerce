using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.HumanResources.API.Decorators.Authentication;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.CreateCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.DeleteCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.UpdateCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.GetCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators;
using Core.Modules.Shared.Domain.Constants;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.HumanResources.API.Controllers;

/// <summary>
/// Manages HR staff collaborator records, sector assignments, employment status, and profile administration.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/human-resources/v1/[controller]")]
public class CollaboratorsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public CollaboratorsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Retrieves a staff collaborator profile by unique identifier.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The collaborator unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Collaborator profile details returned.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> GetCollaboratorById([FromServices] AbstractValidator<GetCollaboratorQuery> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new GetCollaboratorQuery(id);
        var validationResults = validator.Validate(command);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }
        
        return Ok(await _bus.InvokeAsync<GetCollaboratorQueryResponse>(command, cancellationToken));
    }

    /// <summary>
    /// Searches staff collaborators filtered by sector, name, or email.
    /// </summary>
    /// <param name="validator">Validator for search query parameters.</param>
    /// <param name="query">Search criteria and filter parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of matching collaborators.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [IsAuthenticated]
    public async Task<IActionResult> SearchCollaborators([FromServices] AbstractValidator<SearchCollaboratorsQuery> validator, [FromQuery] SearchCollaboratorsQuery query, CancellationToken cancellationToken)
    {
        var validationResults = validator.Validate(query);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        return Ok(await _bus.InvokeAsync<List<SearchCollaboratorsQueryResponse>>(query, cancellationToken));
    }
    
    /// <summary>
    /// Creates a new staff collaborator profile and raises an integration event for IAM provisioning.
    /// </summary>
    /// <param name="validator">Validator for collaborator creation command.</param>
    /// <param name="handler">Command handler.</param>
    /// <param name="command">Collaborator profile creation payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Collaborator successfully created.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    [IsAuthenticated]
    public async Task<IActionResult> CreateCollaborator(
        [FromServices] AbstractValidator<CreateCollaboratorCommand> validator,
        [FromServices] ICreateCollaboratorCommandHandler handler,
        [FromBody] CreateCollaboratorCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        return Ok(await handler.Handle(command, cancellationToken));
    }
    
    /// <summary>
    /// Updates staff collaborator personal information, sectors, or job title.
    /// </summary>
    /// <param name="validator">Validator for update command.</param>
    /// <param name="command">Collaborator update payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Collaborator successfully updated.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPut]
    [IsAuthenticated]
    public async Task<IActionResult> UpdateCollaborator([FromServices] AbstractValidator<UpdateCollaboratorCommand> validator, [FromBody] UpdateCollaboratorCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        return Ok(await _bus.InvokeAsync<UpdateCollaboratorCommandResponse>(command, cancellationToken));
    }

    /// <summary>
    /// Deactivates and deletes a staff collaborator record.
    /// </summary>
    /// <param name="validator">Validator for delete command.</param>
    /// <param name="id">The collaborator unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Collaborator deleted successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> DeleteCollaborator([FromServices] AbstractValidator<DeleteCollaboratorCommand> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCollaboratorCommand(id);

        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        await _bus.InvokeAsync(command, cancellationToken);
        return Ok();
    }
}
