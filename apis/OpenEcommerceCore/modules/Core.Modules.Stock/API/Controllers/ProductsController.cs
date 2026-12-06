using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Stock.API.Decorators.Authentication;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.AddImageToProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.RemoveImageFromProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchProduct;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Stock.API.Controllers;

/// <summary>
/// Manages catalog product lifecycle, technical specifications, multi-tier details, search filtering, and media assets.
/// </summary>
[IsAuthenticated]
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("/api/stock/v1/[controller]")]
public class ProductsController : ControllerBase
{ 
    private readonly IMessageBus _bus;
   
    public ProductsController(IMessageBus bus)
    {
        _bus = bus;
    }
    
    /// <summary>
    /// Creates a new catalog product with brand associations, tags, and nested specification details.
    /// </summary>
    /// <param name="validator">Validator for product creation command.</param>
    /// <param name="command">Product creation payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Product successfully created.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromServices] AbstractValidator<CreateProductCommand> validator, [FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
   
        var resource = await _bus.InvokeAsync<CreateProductCommandResponse>(command, cancellationToken);
        return Ok(resource);
    }
   
    /// <summary>
    /// Retrieves a single catalog product by its unique identifier.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The product unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Product details retrieved.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetProduct([FromServices] AbstractValidator<GetProductQuery> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new GetProductQuery
        {
            Id = id
        };
   
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
   
        var product = await _bus.InvokeAsync<GetProductQueryResponse>(command, cancellationToken);
        return Ok(product);
    }
   
    /// <summary>
    /// Searches products with filtering by category, brand, and pricing with pagination.
    /// </summary>
    /// <param name="validator">Validator for search query parameters.</param>
    /// <param name="query">Search criteria and pagination parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of matching products.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    public async Task<IActionResult> SearchProducts([FromServices] AbstractValidator<SearchProductQuery> validator, [FromQuery] SearchProductQuery query, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
   
        return Ok(await _bus.InvokeAsync<PaginatedList<SearchProductQueryResponse>>(query, cancellationToken));
    }
   
    /// <summary>
    /// Updates product attributes, pricing, stock count, and specification details.
    /// </summary>
    /// <param name="validator">Validator for update command.</param>
    /// <param name="command">Product update payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Product successfully updated.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPut]
    public async Task<IActionResult> UpdateProduct([FromServices] AbstractValidator<UpdateProductCommand> validator, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
   
        var resource = await _bus.InvokeAsync<UpdateProductCommandResponse>(command, cancellationToken);
        return Ok(resource);
    }
   
    /// <summary>
    /// Deletes a product and its associated details from the catalog.
    /// </summary>
    /// <param name="validator">Validator for delete command.</param>
    /// <param name="id">The product unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Product deleted successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> DeleteProduct([FromServices] AbstractValidator<DeleteProductCommand> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand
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
     
    /// <summary>
    /// Uploads and attaches a product image to Azure Blob Storage and product record.
    /// </summary>
    /// <param name="validator">Validator for upload command.</param>
    /// <param name="command">Form data with image binary and product metadata.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Product image successfully uploaded.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    [Route("images")]
    public async Task<IActionResult> AddImageToProduct([FromServices] AbstractValidator<AddImageToProductCommand> validator, [FromForm] AddImageToProductCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var resource = await _bus.InvokeAsync<AddImageToProductCommandResponse>(command, cancellationToken);
        return Ok(resource);
    }
     
    /// <summary>
    /// Removes a product image from Azure Blob Storage and deletes its database record.
    /// </summary>
    /// <param name="validator">Validator for image removal command.</param>
    /// <param name="id">The image unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Product image successfully removed.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete]
    [Route("images/{id}")]
    public async Task<IActionResult> RemoveImageFromProduct([FromServices] AbstractValidator<RemoveImageFromProductCommand> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new RemoveImageFromProductCommand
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
