using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.ListCustomerAddresses;
using Core.Modules.Customers.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Customers.Application.Queries.ListCustomerAddresses;

public class ListCustomerAddressesQueryValidator : AbstractValidator<ListCustomerAddressesQuery>
{
    public ListCustomerAddressesQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required.");
    }
}

internal class ListCustomerAddressesQueryHandler : IListCustomerAddressesQueryHandler
{
    private readonly ICustomersContext _context;

    public ListCustomerAddressesQueryHandler(ICustomersContext context)
    {
        _context = context;
    }

    public async Task<List<CustomerAddressResponse>> Handle(ListCustomerAddressesQuery request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);

        if (customer is null)
        {
            throw new CustomerNotFoundException($"UserId: {request.UserId}");
        }

        var addresses = await _context.Addresses
            .Where(a => a.CustomerId == customer.Id)
            .ToListAsync(cancellationToken);

        return addresses.Select(a => new CustomerAddressResponse
        {
            Id = a.Id,
            CustomerId = a.CustomerId,
            Type = a.Type.ToString(),
            Street = a.Street,
            Neighbourhood = a.Neighbourhood,
            State = a.State,
            ZipCode = a.ZipCode,
            IsDefault = a.IsDefault
        }).ToList();
    }
}
