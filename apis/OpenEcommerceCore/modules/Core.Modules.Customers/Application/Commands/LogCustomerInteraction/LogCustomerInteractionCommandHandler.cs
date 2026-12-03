using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.LogCustomerInteraction;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Entities;
using Core.Modules.Customers.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Customers.Application.Commands.LogCustomerInteraction;

public class LogCustomerInteractionCommandValidator : AbstractValidator<LogCustomerInteractionCommand>
{
    public LogCustomerInteractionCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("CustomerId is required.");

        RuleFor(x => x.StaffName)
            .NotEmpty()
            .WithMessage("StaffName is required.")
            .MaximumLength(255);

        RuleFor(x => x.Notes)
            .NotEmpty()
            .WithMessage("Notes are required.")
            .MaximumLength(2000);
    }
}

internal class LogCustomerInteractionCommandHandler : ILogCustomerInteractionCommandHandler
{
    private readonly ICustomersContext _context;

    public LogCustomerInteractionCommandHandler(ICustomersContext context)
    {
        _context = context;
    }

    public async Task<CustomerInteractionResponse> Handle(LogCustomerInteractionCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);

        if (customer is null)
        {
            throw new CustomerNotFoundException(request.CustomerId);
        }

        var interaction = CustomerInteraction.Create(
            customerId: customer.Id,
            staffCollaboratorId: request.StaffCollaboratorId,
            staffName: request.StaffName,
            type: request.Type,
            notes: request.Notes);

        _context.Interactions.Add(interaction);
        await _context.SaveChangesAsync(cancellationToken);

        return new CustomerInteractionResponse
        {
            Id = interaction.Id,
            CustomerId = interaction.CustomerId,
            StaffCollaboratorId = interaction.StaffCollaboratorId,
            StaffName = interaction.StaffName,
            Type = interaction.Type.ToString(),
            Notes = interaction.Notes,
            CreatedAt = interaction.CreatedAt
        };
    }
}
