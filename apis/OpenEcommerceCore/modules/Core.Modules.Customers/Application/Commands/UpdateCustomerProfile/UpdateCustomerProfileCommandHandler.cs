using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.UpdateCustomerProfile;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Customers.Application.Commands.UpdateCustomerProfile;

public class UpdateCustomerProfileCommandValidator : AbstractValidator<UpdateCustomerProfileCommand>
{
    public UpdateCustomerProfileCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(255);
    }
}

internal class UpdateCustomerProfileCommandHandler : IUpdateCustomerProfileCommandHandler
{
    private readonly ICustomersContext _context;

    public UpdateCustomerProfileCommandHandler(ICustomersContext context)
    {
        _context = context;
    }

    public async Task<CustomerProfileResponse> Handle(UpdateCustomerProfileCommand request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .Include(c => c.Addresses)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);

        if (customer is null)
        {
            throw new CustomerNotFoundException($"UserId: {request.UserId}");
        }

        customer.UpdateProfile(request.Name, request.Phone);
        await _context.SaveChangesAsync(cancellationToken);

        return new CustomerProfileResponse
        {
            Id = customer.Id,
            UserId = customer.UserId,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Segment = customer.Segment.ToString(),
            Status = customer.Status.ToString(),
            TotalSpend = customer.TotalSpend,
            OrderCount = customer.OrderCount,
            CreatedAt = customer.CreatedAt,
            Addresses = customer.Addresses.Select(a => new CustomerAddressResponse
            {
                Id = a.Id,
                CustomerId = a.CustomerId,
                Type = a.Type.ToString(),
                Street = a.Street,
                Neighbourhood = a.Neighbourhood,
                State = a.State,
                ZipCode = a.ZipCode,
                IsDefault = a.IsDefault
            }).ToList()
        };
    }
}
