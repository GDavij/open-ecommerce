using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Domain.Contracts.Http;
using Core.Modules.Finance.Domain.Contracts.Http.Models;
using Core.Modules.Shared.Domain.Constants;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Finance.API.Controllers;

/// <summary>
/// Manages supplier vendor invoices, registration, payment settlement, and accounts payable ledger.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.FinanceAuthorize)]
[ApiController]
[Route("api/finance/v1/[controller]")]
public class FinanceInvoicesController : ControllerBase
{
    private readonly IMessageBus _bus;

    public FinanceInvoicesController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Lists vendor invoices filtered optionally by supplier identifier.
    /// </summary>
    /// <param name="supplierId">Optional supplier unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of vendor invoices.</response>
    [HttpGet]
    public async Task<IActionResult> ListInvoices([FromQuery] Guid? supplierId, CancellationToken cancellationToken)
    {
        var query = new ListInvoicesQuery { SupplierId = supplierId };
        var result = await _bus.InvokeAsync<List<VendorInvoiceResponse>>(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Registers a new vendor invoice for supplier procurement.
    /// </summary>
    /// <param name="validator">Validator for registration command.</param>
    /// <param name="command">Invoice payload including supplier, invoice number, amount, and due date.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Vendor invoice successfully registered.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    public async Task<IActionResult> RegisterInvoice(
        [FromServices] AbstractValidator<RegisterVendorInvoiceCommand> validator,
        [FromBody] RegisterVendorInvoiceCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<VendorInvoiceResponse>(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Records payment settlement for a vendor invoice.
    /// </summary>
    /// <param name="validator">Validator for payment command.</param>
    /// <param name="id">The invoice unique identifier.</param>
    /// <param name="command">Payment details including transaction reference and payment date.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Invoice payment processed.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("{id}/pay")]
    public async Task<IActionResult> PayInvoice(
        [FromServices] AbstractValidator<PayVendorInvoiceCommand> validator,
        [FromRoute] Guid id,
        [FromBody] PayVendorInvoiceCommand command,
        CancellationToken cancellationToken)
    {
        if (command.InvoiceId != id && command.InvoiceId == Guid.Empty)
        {
            command = command with { InvoiceId = id };
        }

        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<VendorInvoiceResponse>(command, cancellationToken);
        return Ok(result);
    }
}
