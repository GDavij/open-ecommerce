using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.HumanResources.API.Decorators.Authentication;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.JobApplications.SendJobApplication;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.JobApplications.UpdateJobApplicationStatus;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.JobApplications.GetJobApplication;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.JobApplications.SearchJobApplications;
using Core.Modules.Shared.Domain.Constants;
using FluentValidation;
using Wolverine;
using Microsoft.AspNetCore.Mvc;

namespace Core.Modules.HumanResources.API.Controllers;

/// <summary>
/// Manages recruitment job applications, candidate resumes, candidate evaluation, and application status changes.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerApiGroups.V1)]
[ApiController]
[Route("api/human-resources/v1/[controller]")]
public class JobApplicationController : ControllerBase
{
    private readonly IMessageBus _bus;

    public JobApplicationController(IMessageBus bus)
    {
        _bus = bus;
    }

    /// <summary>
    /// Submits a candidate job application along with resume/curriculum vitae document.
    /// </summary>
    /// <param name="validator">Validator for application submission command.</param>
    /// <param name="command">Form data with candidate details, target job, and resume file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Job application submitted successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPost]
    public async Task<IActionResult> SendJobApplication([FromServices] AbstractValidator<SendJobApplicationCommand> validator, [FromForm] SendJobApplicationCommand command, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        await _bus.InvokeAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Searches candidate job applications filtered by status, sector, or candidate name.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="query">Search criteria and filter parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of candidate job applications.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet]
    [IsAuthenticated]
    public async Task<IActionResult> SearchJobApplications([FromServices] AbstractValidator<SearchJobApplicationsQuery> validator, [FromQuery] SearchJobApplicationsQuery query, CancellationToken cancellationToken)
    {
        var validationResult = validator.Validate(query);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        return Ok(await _bus.InvokeAsync<List<SearchJobApplicationsQueryResponse>>(query, cancellationToken));
    }

    /// <summary>
    /// Retrieves a candidate job application by unique identifier.
    /// </summary>
    /// <param name="validator">Validator for query parameters.</param>
    /// <param name="id">The job application unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Job application details returned.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpGet("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> GetJobApplication([FromServices] AbstractValidator<GetJobApplicationQuery> validator, [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetJobApplicationQuery(id);
        var validationResults = validator.Validate(query);
        if (!validationResults.IsValid)
        {
            return BadRequest(validationResults.Errors);
        }

        return Ok(await _bus.InvokeAsync<GetJobApplicationQueryResponse>(query, cancellationToken));
    }
    
    /// <summary>
    /// Updates the hiring status (e.g. InReview, Accepted, Rejected) of a candidate job application.
    /// </summary>
    /// <param name="validator">Validator for status update command.</param>
    /// <param name="id">The job application unique identifier.</param>
    /// <param name="body">Updated application status.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Job application status updated successfully.</response>
    /// <response code="400">Request validation failed.</response>
    [HttpPatch("{id}")]
    [IsAuthenticated]
    public async Task<IActionResult> UpdateJobApplicationStatus([FromServices] AbstractValidator<UpdateJobApplicationStatusCommand> validator, [FromRoute] Guid id, [FromBody] HttpApiUpdateJobApplicationStatusRequestSchema body, CancellationToken cancellationToken)
    {
        var command = new UpdateJobApplicationStatusCommand(id, body.Status);
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        
        return Ok(await _bus.InvokeAsync<UpdateJobApplicationStatusCommandResponse>(command, cancellationToken));
    }
}
