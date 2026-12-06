using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Stock.API.Decorators.Authentication;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchBrand;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Stock.API.Controllers;

/// <summary>
/// Manages manufacturer and designer brand records and catalog categorization.
/// </summary>
[IsAuthenticated]
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("/api/stock/v1/[controller]")]
public class BrandsController : ControllerBase 
{
    private readonly IMessageBus _bus;
    
    public BrandsController(IMessageBus bus)
    {
        _bus = bus;
    }
    
    /// <summary>
    /// Creates a new brand record.
    /// </summary>
    /// <param name="validator">Validator for brand creation command.</param>
    /// <param name="command">Brand creation payload including name and description.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Brand created successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    public async Task<IActionResult> CreateBrand([FromServices] AbstractValidator<CreateBrandCommand> validator, [FromBody] CreateBrandCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var resource = await _bus.InvokeAsync<CreateBrandCommandResponse>(command, cancellationToken);

        return Ok(resource);
    }

    /// <summary>
    /// Retrieves a single brand record by unique identifier.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The brand unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Brand details retrieved.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetBrand([FromServices] AbstractValidator<GetBrandQuery> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetBrandQuery
        {
            Id = id
        };

        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        return Ok(await _bus.InvokeAsync<GetBrandQueryResponse>(query, cancellationToken));
    }

    /// <summary>
    /// Searches brand records by name with pagination.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="query">Brand search filter and pagination options.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of matching brands.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    public async Task<IActionResult> SearchBrand([FromServices] AbstractValidator<SearchBrandQuery> validator, [FromQuery] SearchBrandQuery query, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(query);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        return Ok(await _bus.InvokeAsync<PaginatedList<SearchBrandQueryResponse>>(query, cancellationToken));
    }

    /// <summary>
    /// Updates brand name and description.
    /// </summary>
    /// <param name="validator">Validator for update command.</param>
    /// <param name="command">Brand update payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Brand updated successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPut]
    public async Task<IActionResult> UpdateBrand([FromServices] AbstractValidator<UpdateBrandCommand> validator, [FromBody] UpdateBrandCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var resource = await _bus.InvokeAsync<UpdateBrandCommandResponse>(command, cancellationToken);

        return Ok(resource);
    }

    /// <summary>
    /// Deletes a brand from the catalog.
    /// </summary>
    /// <param name="validator">Validator for delete command.</param>
    /// <param name="id">The brand unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Brand deleted successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> DeleteBrand([FromServices] AbstractValidator<DeleteBrandCommand> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteBrandCommand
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
