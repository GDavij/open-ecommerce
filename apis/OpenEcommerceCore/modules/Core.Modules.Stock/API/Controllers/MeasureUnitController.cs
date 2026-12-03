using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Stock.API.Decorators.Authentication;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateMeasureUnit;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteMeasureUnit;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateMeasureUnit;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetMeasureUnit;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.ListMeasureUnits;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Stock.API.Controllers;

/// <summary>
/// Manages physical units of measure (weight, volume, dimensions, metrics) for product technical details.
/// </summary>
[IsAuthenticated]
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("/api/stock/v1/[controller]")]
public class MeasureUnitController : ControllerBase
{
    private readonly IMessageBus _bus;
       
    public MeasureUnitController(IMessageBus bus)
    {
        _bus = bus; 
    }
        
    /// <summary>
    /// Creates a new measurement unit (e.g. kg, cm, liters).
    /// </summary>
    /// <param name="validator">Validator for unit creation command.</param>
    /// <param name="command">Unit creation payload including name and symbol.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Measure unit created successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    public async Task<IActionResult> CreateMeasureUnit([FromServices] AbstractValidator<CreateMeasureUnitCommand> validator, [FromBody] CreateMeasureUnitCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var resource = await _bus.InvokeAsync<CreateMeasureUnitCommandResponse>(command, cancellationToken);
        return Ok(resource);
    }

    /// <summary>
    /// Retrieves a single measurement unit by unique identifier.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The measure unit unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Measure unit details retrieved.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetMeasureUnit([FromServices] AbstractValidator<GetMeasureUnitQuery> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetMeasureUnitQuery
        {
            Id = id
        };

        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        
        return Ok(await _bus.InvokeAsync<GetMeasureUnitQueryResponse>(query, cancellationToken));
    }

    /// <summary>
    /// Lists all measurement units with pagination.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="query">Pagination options.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of measure units.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    public async Task<IActionResult> ListMeasureUnits([FromServices] AbstractValidator<ListMeasureUnitsQuery> validator, [FromQuery] ListMeasureUnitsQuery query, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        return Ok(await _bus.InvokeAsync<PaginatedList<ListMeasureUnitsQueryResponse>>(query, cancellationToken));
    }

    /// <summary>
    /// Updates measurement unit name and symbol.
    /// </summary>
    /// <param name="validator">Validator for update command.</param>
    /// <param name="command">Measure unit update payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Measure unit updated successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPut]
    public async Task<IActionResult> UpdateMeasureUnit([FromServices] AbstractValidator<UpdateMeasureUnitCommand> validator, [FromBody] UpdateMeasureUnitCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var resource = await _bus.InvokeAsync<UpdateMeasureUnitCommandResponse>(command, cancellationToken);
        return Ok(resource);
    }

    /// <summary>
    /// Deletes a measurement unit from the system.
    /// </summary>
    /// <param name="validator">Validator for delete command.</param>
    /// <param name="id">The measure unit unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Measure unit deleted successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> DeleteMeasureUnit([FromServices] AbstractValidator<DeleteMeasureUnitCommand> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteMeasureUnitCommand
        {
            Id = id
        };

        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        await _bus.InvokeAsync(command, cancellationToken);

        return Ok();
    }
}
