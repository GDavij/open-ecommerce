using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Queries;
using Core.Modules.Invoicing.Domain.Models;
using Core.Modules.Shared.Domain.Constants;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.Invoicing.API.Controllers;

/// <summary>
/// Manages Brazilian fiscal electronic invoices (NF-e), state-specific tax calculations (ICMS, DIFAL, PIS, COFINS), and SEFAZ digital transmissions.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[Authorize(Policy = AuthPolicies.InvoicingManage)]
[ApiController]
[Route("api/invoicing/v1/[controller]")]
public class FiscalInvoicesController : ControllerBase
{
    private readonly IMessageBus _bus;

    public FiscalInvoicesController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Lists all issued, authorized, or pending Brazilian fiscal electronic invoices (NF-e).
    /// </summary>
    /// <param name="status">Optional status filter (e.g. Authorized, PendingAuthorization, Cancelled).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of fiscal invoices.</response>
    [HttpGet]
    public async Task<IActionResult> GetInvoices(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _bus.InvokeAsync<IReadOnlyList<FiscalInvoiceResponse>>(
            new GetFiscalInvoicesQuery(status), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Issues a new fiscal invoice (NF-e) applying Brazilian State tax calculation strategies and generating a 44-digit access key.
    /// </summary>
    /// <param name="validator">Validator for issue fiscal invoice command.</param>
    /// <param name="command">Invoice issuance parameters including origin/destination state, customer tax ID, and line items.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Fiscal invoice issued successfully with calculated taxes and generated access key.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    public async Task<IActionResult> IssueInvoice(
        [FromServices] IValidator<IssueFiscalInvoiceCommand> validator,
        [FromBody] IssueFiscalInvoiceCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<FiscalInvoiceResponse>(command, cancellationToken);
        return Created($"/api/invoicing/v1/FiscalInvoices/{result.Id}", result);
    }

    /// <summary>
    /// Transmits a pending fiscal invoice to the SEFAZ tax authority web service for digital authorization protocol.
    /// </summary>
    /// <param name="validator">Validator for transmit command.</param>
    /// <param name="id">The fiscal invoice unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Invoice processed by SEFAZ and authorization protocol recorded.</response>
    /// <response code="400">Request validation failed.</response>
    /// <response code="404">Fiscal invoice not found.</response>
    [HttpPost("{id:guid}/transmit")]
    public async Task<IActionResult> TransmitToSefaz(
        [FromServices] IValidator<TransmitFiscalInvoiceCommand> validator,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new TransmitFiscalInvoiceCommand(id);
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var result = await _bus.InvokeAsync<FiscalInvoiceResponse>(command, cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves a fiscal invoice by its unique identifier including items and full tax breakdown.
    /// </summary>
    /// <param name="id">The fiscal invoice unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Returns the fiscal invoice details.</response>
    /// <response code="404">Fiscal invoice not found.</response>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _bus.InvokeAsync<FiscalInvoiceResponse?>(new GetFiscalInvoiceByIdQuery(id), cancellationToken);
        if (result == null)
            return NotFound(new { message = $"Fiscal invoice with ID {id} was not found." });

        return Ok(result);
    }

    /// <summary>
    /// Audits a fiscal invoice against an uploaded DANFE document or triggers automated AI document reconciliation.
    /// </summary>
    /// <param name="validator">Validator for audit fiscal document command.</param>
    /// <param name="id">The fiscal invoice unique identifier.</param>
    /// <param name="request">Optional document content and provider selection.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Document audited and reconciled against issued SEFAZ invoice.</response>
    /// <response code="400">Request validation failed.</response>
    /// <response code="404">Fiscal invoice not found.</response>
    [HttpPost("{id:guid}/audit")]
    public async Task<IActionResult> AuditInvoice(
        [FromServices] IValidator<AuditFiscalDocumentCommand> validator,
        [FromRoute] Guid id,
        [FromBody] AuditFiscalInvoiceRequest? request,
        CancellationToken cancellationToken)
    {
        var command = new AuditFiscalDocumentCommand(id, request?.DocumentContent, request?.ProviderName);
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var result = await _bus.InvokeAsync<FiscalAuditResponse>(command, cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves historical AI audit logs and reconciliation verdicts for a fiscal invoice.
    /// </summary>
    /// <param name="id">The fiscal invoice unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of AI audit logs.</response>
    [HttpGet("{id:guid}/audits")]
    public async Task<IActionResult> GetAudits([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _bus.InvokeAsync<IReadOnlyList<FiscalAuditResponse>>(new GetFiscalInvoiceAuditsQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Analyzes an arbitrary fiscal document using AI Intelligent Document Processing (IDP) and verifies its Modulo 11 access key.
    /// </summary>
    /// <param name="validator">Validator for analyze fiscal document command.</param>
    /// <param name="command">Raw document content and target provider.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Extracted document fields and checksum verification.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("analyze-document")]
    public async Task<IActionResult> AnalyzeDocument(
        [FromServices] IValidator<AnalyzeFiscalDocumentCommand> validator,
        [FromBody] AnalyzeFiscalDocumentCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<StandaloneDocumentAnalysisResponse>(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Simulates Brazilian NF-e invoice issuance with ML-assisted Shipper and Receiver cross-validation.
    /// </summary>
    /// <param name="validator">Validator for simulation command.</param>
    /// <param name="command">Shipper and receiver declarations with declared cargo items.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Simulated NF-e with 44-digit access key, tax breakdown, and ML consistency telemetry.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("simulate-generation")]
    public async Task<IActionResult> SimulateGeneration(
        [FromServices] IValidator<SimulateFiscalInvoiceGenerationCommand> validator,
        [FromBody] SimulateFiscalInvoiceGenerationCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<SimulatedFiscalInvoiceResponse>(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Evaluates cross-validation consistency and tax jurisdiction harmony between Shipper and Receiver declarations using ML heuristics.
    /// </summary>
    /// <param name="validator">Validator for shipper-receiver validation command.</param>
    /// <param name="command">Shipper and receiver declarations.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">ML consistency score, recommended CFOP, and discrepancy flags.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost("validate-shipper-receiver")]
    public async Task<IActionResult> ValidateShipperReceiver(
        [FromServices] IValidator<ValidateShipperReceiverCommand> validator,
        [FromBody] ValidateShipperReceiverCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        var result = await _bus.InvokeAsync<MlFiscalValidationResult>(command, cancellationToken);
        return Ok(result);
    }
}
