using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Stock.API.Decorators.Authentication;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateProductTag;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProductTag;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateProductTag;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetProductTag;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.ListProductTags;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Stock.API.Controllers;

/// <summary>
/// Manages catalog taxonomy tags, product categorization, and search classification.
/// </summary>
[IsAuthenticated]
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("/api/stock/v1/[controller]")]
public class TagsController : ControllerBase
{
    private readonly IMessageBus _bus;
    
    public TagsController(IMessageBus bus)
    {
        _bus = bus;
    }
    
    /// <summary>
    /// Creates a new product categorization tag.
    /// </summary>
    /// <param name="validator">Validator for tag creation command.</param>
    /// <param name="command">Tag creation payload including name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Tag successfully created.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    public async Task<IActionResult> CreateTag([FromServices] AbstractValidator<CreateProductTagCommand> validator, [FromBody] CreateProductTagCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
    
        var response = await _bus.InvokeAsync<CreateProductTagCommandResponse>(command, cancellationToken);
        return Ok(response);
    }
    
    /// <summary>
    /// Retrieves a single taxonomy tag by unique identifier.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The tag unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Tag details returned.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetTag([FromServices] AbstractValidator<GetProductTagQuery> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductTagQuery 
        {
            Id = id
        };
    
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
    
        return Ok(await _bus.InvokeAsync<GetProductTagQueryResponse>(query, cancellationToken));
    }
    
    /// <summary>
    /// Lists all product taxonomy tags with pagination.
    /// </summary>
    /// <param name="validator">Validator for list query parameters.</param>
    /// <param name="query">Pagination parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of tags.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    public async Task<IActionResult> ListTags([FromServices] AbstractValidator<ListProductTagsQuery> validator, [FromQuery] ListProductTagsQuery query, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
    
        return Ok(await _bus.InvokeAsync<PaginatedList<ListProductTagsQueryResponse>>(query, cancellationToken));
    }
    
    /// <summary>
    /// Updates the name of a taxonomy tag.
    /// </summary>
    /// <param name="validator">Validator for update command.</param>
    /// <param name="command">Tag update payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Tag updated successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPut]
    public async Task<IActionResult> UpdateTag([FromServices] AbstractValidator<UpdateProductTagCommand> validator, [FromBody] UpdateProductTagCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
    
        var response = await _bus.InvokeAsync<UpdateProductTagCommandResponse>(command, cancellationToken);
        return Ok(response);
    }
    
    /// <summary>
    /// Deletes a taxonomy tag from the system.
    /// </summary>
    /// <param name="validator">Validator for delete command.</param>
    /// <param name="id">The tag unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Tag deleted successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> DeleteTag([FromServices] AbstractValidator<DeleteProductTagCommand> validator,
        [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteProductTagCommand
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
