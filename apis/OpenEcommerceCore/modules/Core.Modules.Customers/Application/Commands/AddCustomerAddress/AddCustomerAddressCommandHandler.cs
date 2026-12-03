using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.AddCustomerAddress;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Entities;
using Core.Modules.Customers.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Customers.Application.Commands.AddCustomerAddress;

public class AddCustomerAddressCommandValidator : AbstractValidator<AddCustomerAddressCommand>
{
    public AddCustomerAddressCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required.");

        RuleFor(x => x.Street)
            .NotEmpty()
            .WithMessage("Street is required.")
            .MaximumLength(255);

        RuleFor(x => x.Neighbourhood)
            .NotEmpty()
            .WithMessage("Neighbourhood is required.")
            .MaximumLength(255);

        RuleFor(x => x.State)
            .NotEmpty()
            .WithMessage("State is required.")
            .MaximumLength(10);

        RuleFor(x => x.ZipCode)
            .GreaterThan(0)
            .WithMessage("ZipCode must be a positive integer.");
    }
}

internal class AddCustomerAddressCommandHandler : IAddCustomerAddressCommandHandler
{
    private readonly ICustomersContext _context;

    public AddCustomerAddressCommandHandler(ICustomersContext context)
    {
        _context = context;
    }

    public async Task<CustomerAddressResponse> Handle(AddCustomerAddressCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);

        if (customer is null)
        {
            throw new CustomerNotFoundException($"UserId: {request.UserId}");
        }

        var address = CustomerAddress.Create(
            customerId: customer.Id,
            type: request.Type,
            street: request.Street,
            neighbourhood: request.Neighbourhood,
            state: request.State,
            zipCode: request.ZipCode,
            isDefault: request.IsDefault);

        _context.Addresses.Add(address);
        await _context.SaveChangesAsync(cancellationToken);

        return new CustomerAddressResponse
        {
            Id = address.Id,
            CustomerId = address.CustomerId,
            Type = address.Type.ToString(),
            Street = address.Street,
            Neighbourhood = address.Neighbourhood,
            State = address.State,
            ZipCode = address.ZipCode,
            IsDefault = address.IsDefault
        };
    }
}
