using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.CreateClientSession;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.SignUpClient;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace Core.Modules.UserAccess.API.Controllers;

/// <summary>
/// Manages e-commerce retail customer self-service registration and authentication sessions.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/user-access/v1/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IMessageBus _bus;

    public ClientsController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Authenticates a retail customer with email and password, issuing a signed JWT Bearer session token.
    /// </summary>
    /// <param name="validator">Validator for credentials payload.</param>
    /// <param name="command">Customer login credentials.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Customer session created successfully.</response>
    /// <response code="400">Invalid login credentials or validation failure.</response>
    [HttpPost("Session")]
    public async Task<IActionResult> CreateClientSession(
        [FromServices] AbstractValidator<CreateClientSessionCommand> validator,
        [FromBody] CreateClientSessionCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<ValidationResult<CreateClientSessionResponse>>(command, cancellationToken);
        return StatusCode((int)result.Code, result);
    }

    /// <summary>
    /// Self-service customer sign up and account registration.
    /// </summary>
    /// <param name="validator">Validator for registration command.</param>
    /// <param name="command">Customer sign up payload including email, name, and password.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">Customer account created successfully.</response>
    /// <response code="400">Request validation failed or email already registered.</response>
    [HttpPost("Signup")]
    public async Task<IActionResult> SignUpClient(
        [FromServices] AbstractValidator<SignUpClientCommand> validator,
        [FromBody] SignUpClientCommand command,
        CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var result = await _bus.InvokeAsync<ValidationResult<SignUpClientResponse>>(command, cancellationToken);
        return StatusCode((int)result.Code, result);
    }
}
