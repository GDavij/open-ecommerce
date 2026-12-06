using System.Threading;
using System.Threading.Tasks;
using Core.Modules.HumanResources.API.Decorators.Authentication;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.States.CreateState;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.States.ListStates;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using FluentValidation;
using Wolverine;
using Microsoft.AspNetCore.Mvc;

namespace Core.Modules.HumanResources.API.Controllers;

/// <summary>
/// Manages geographic state and regional jurisdiction master records for employment contracts and tax compliance.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/human-resources/v1/[controller]")]
public class StatesController : ControllerBase
{
    private readonly IMessageBus _bus;

    public StatesController(IMessageBus bus)
    {
        _bus = bus;
    }
    
    /// <summary>
    /// Creates a new geographic state or regional jurisdiction record.
    /// </summary>
    /// <param name="validator">Validator for state creation command.</param>
    /// <param name="command">State creation payload including name and acronym.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">State successfully created.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    [IsAuthenticated]
    public async Task<IActionResult> CreateState([FromServices] AbstractValidator<CreateStateCommand> validator, [FromBody] CreateStateCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        return Ok(await _bus.InvokeAsync<CreateStateCommandResponse>(command, cancellationToken));
    }

    /// <summary>
    /// Lists all geographic state records with pagination.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="query">Pagination parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of geographic states.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [IsAuthenticated]
    public async Task<IActionResult> ListStates([FromServices] AbstractValidator<ListStatesQuery> validator, [FromQuery] ListStatesQuery query, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        return Ok(await _bus.InvokeAsync<PaginatedList<ListStatesQueryResponse>>(query, cancellationToken));
    }
}
