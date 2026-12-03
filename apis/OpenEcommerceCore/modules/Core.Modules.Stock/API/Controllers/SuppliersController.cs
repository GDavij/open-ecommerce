using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Stock.API.Decorators.Authentication;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchSuppliers;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Stock.API.Controllers;

/// <summary>
/// Manages supplier master data, commercial registration, contacts, and procurement vendors.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/stock/v1/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly IMessageBus _bus;

    public SuppliersController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Registers a new commercial supplier vendor.
    /// </summary>
    /// <param name="validator">Validator for supplier creation command.</param>
    /// <param name="command">Supplier creation payload including legal name, trade name, and tax identification.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Supplier successfully registered.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    [IsAuthenticated]
    public async Task<IActionResult> CreateSupplier(
        [FromServices] AbstractValidator<CreateSupplierCommand> validator,
        [FromBody] CreateSupplierCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _bus.InvokeAsync<CreateSupplierCommandResponse>(command, cancellationToken);
        return Created(response.Resource, response);
    }

    /// <summary>
    /// Searches supplier vendors with keyword filtering and pagination.
    /// </summary>
    /// <param name="validator">Validator for search query parameters.</param>
    /// <param name="query">Search criteria and pagination options.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of matching suppliers.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [IsAuthenticated]
    public async Task<IActionResult> SearchSuppliers(
        [FromServices] AbstractValidator<SearchSuppliersQuery> validator,
        [FromQuery] SearchSuppliersQuery query,
        CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<PaginatedList<SearchSuppliersQueryResponse>>(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a single supplier vendor by unique identifier.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The supplier unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Supplier details retrieved.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> GetSupplier(
        [FromServices] AbstractValidator<GetSupplierQuery> validator,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetSupplierQuery(id);
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<GetSupplierQueryResponse>(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Updates supplier vendor contact, address, or commercial details.
    /// </summary>
    /// <param name="validator">Validator for update command.</param>
    /// <param name="command">Supplier update payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Supplier successfully updated.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPut]
    [IsAuthenticated]
    public async Task<IActionResult> UpdateSupplier(
        [FromServices] AbstractValidator<UpdateSupplierCommand> validator,
        [FromBody] UpdateSupplierCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _bus.InvokeAsync<UpdateSupplierCommandResponse>(command, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Deactivates and deletes a supplier vendor record.
    /// </summary>
    /// <param name="validator">Validator for delete command.</param>
    /// <param name="id">The supplier unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="204">Supplier deleted successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpDelete("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> DeleteSupplier(
        [FromServices] AbstractValidator<DeleteSupplierCommand> validator,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteSupplierCommand(id);
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        await _bus.InvokeAsync(command, cancellationToken);
        return NoContent();
    }
}
