using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.AddCustomerAddress;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.LogCustomerInteraction;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.UpdateCustomerProfile;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.GetCustomerById;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.GetCustomerProfile;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.ListCustomerAddresses;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.SearchCustomers;
using Core.Modules.Customers.Domain.Enums;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.DataStructures;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Customers.API.Controllers;

/// <summary>
/// Manages customer CRM profiles, delivery addresses, customer segmentation, and interaction timeline logs.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.CustomersManage)]
[ApiController]
[Route("api/customers/v1")]
public class CustomersController : ControllerBase
{
    private readonly IMessageBus _bus;

    public CustomersController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Retrieves the profile details of the authenticated customer.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="userId">The unique identifier of the customer user.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Customer profile successfully retrieved.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile(
        [FromServices] AbstractValidator<GetCustomerProfileQuery> validator,
        [FromQuery] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetCustomerProfileQuery { UserId = userId };
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var profile = await _bus.InvokeAsync<CustomerProfileResponse>(query, cancellationToken);
        return Ok(profile);
    }

    /// <summary>
    /// Updates the profile attributes and preferred contact details of the authenticated customer.
    /// </summary>
    /// <param name="validator">Validator for the command payload.</param>
    /// <param name="command">Profile update data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Customer profile successfully updated.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile(
        [FromServices] AbstractValidator<UpdateCustomerProfileCommand> validator,
        [FromBody] UpdateCustomerProfileCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var profile = await _bus.InvokeAsync<CustomerProfileResponse>(command, cancellationToken);
        return Ok(profile);
    }

    /// <summary>
    /// Lists all delivery and billing addresses associated with the authenticated customer.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="userId">The unique identifier of the customer user.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of addresses successfully retrieved.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("me/addresses")]
    public async Task<IActionResult> GetMyAddresses(
        [FromServices] AbstractValidator<ListCustomerAddressesQuery> validator,
        [FromQuery] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new ListCustomerAddressesQuery { UserId = userId };
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var addresses = await _bus.InvokeAsync<System.Collections.Generic.List<CustomerAddressResponse>>(query, cancellationToken);
        return Ok(addresses);
    }

    /// <summary>
    /// Adds a new delivery address to the customer's address book.
    /// </summary>
    /// <param name="validator">Validator for the address creation command.</param>
    /// <param name="command">Address details including street, city, postal code, and default flag.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Address successfully added.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("me/addresses")]
    public async Task<IActionResult> AddAddress(
        [FromServices] AbstractValidator<AddCustomerAddressCommand> validator,
        [FromBody] AddCustomerAddressCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var address = await _bus.InvokeAsync<CustomerAddressResponse>(command, cancellationToken);
        return Ok(address);
    }

    /// <summary>
    /// Searches customer accounts filtered by CRM segment, name, or email with pagination.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="segment">Optional customer segment filter (Regular, VIP, Corporate, Inactive).</param>
    /// <param name="searchTerm">Optional search keyword matching customer name or email.</param>
    /// <param name="page">Page index (default 1).</param>
    /// <param name="pageSize">Page size limit (default 10).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Paginated list of customer summaries.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    public async Task<IActionResult> SearchCustomers(
        [FromServices] AbstractValidator<SearchCustomersQuery> validator,
        [FromQuery] CustomerSegment? segment,
        [FromQuery] string? searchTerm,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new SearchCustomersQuery
        {
            Segment = segment,
            SearchTerm = searchTerm,
            Page = page,
            PageSize = pageSize
        };

        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var results = await _bus.InvokeAsync<PaginatedList<CustomerSummaryResponse>>(query, cancellationToken);
        return Ok(results);
    }

    /// <summary>
    /// Retrieves detailed CRM profile information for a customer by unique ID.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The customer unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Customer detailed profile returned.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(
        [FromServices] AbstractValidator<GetCustomerByIdQuery> validator,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetCustomerByIdQuery { CustomerId = id };
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var customer = await _bus.InvokeAsync<CustomerDetailResponse>(query, cancellationToken);
        return Ok(customer);
    }

    /// <summary>
    /// Logs a CRM interaction (support call, email, note, meeting) to the customer timeline.
    /// </summary>
    /// <param name="validator">Validator for command payload.</param>
    /// <param name="id">The customer unique identifier.</param>
    /// <param name="command">Interaction details including channel, summary, and agent ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Interaction successfully recorded.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{id}/interactions")]
    public async Task<IActionResult> LogInteraction(
        [FromServices] AbstractValidator<LogCustomerInteractionCommand> validator,
        [FromRoute] Guid id,
        [FromBody] LogCustomerInteractionCommand command,
        CancellationToken cancellationToken)
    {
        if (command.CustomerId != id && command.CustomerId == Guid.Empty)
        {
            command = command with { CustomerId = id };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var interaction = await _bus.InvokeAsync<CustomerInteractionResponse>(command, cancellationToken);
        return Ok(interaction);
    }
}
