using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.GetCustomerById;
using Core.Modules.Customers.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Customers.Application.Queries.GetCustomerById;

public class GetCustomerByIdQueryValidator : AbstractValidator<GetCustomerByIdQuery>
{
    public GetCustomerByIdQueryValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("CustomerId is required.");
    }
}

internal class GetCustomerByIdQueryHandler : IGetCustomerByIdQueryHandler
{
    private readonly ICustomersContext _context;

    public GetCustomerByIdQueryHandler(ICustomersContext context)
    {
        _context = context;
    }

    public async Task<CustomerDetailResponse> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .Include(c => c.Addresses)
            .Include(c => c.Interactions)
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);

        if (customer is null)
        {
            throw new CustomerNotFoundException(request.CustomerId);
        }

        return new CustomerDetailResponse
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
            }).ToList(),
            Interactions = customer.Interactions
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => new CustomerInteractionResponse
                {
                    Id = i.Id,
                    CustomerId = i.CustomerId,
                    StaffCollaboratorId = i.StaffCollaboratorId,
                    StaffName = i.StaffName,
                    Type = i.Type.ToString(),
                    Notes = i.Notes,
                    CreatedAt = i.CreatedAt
                }).ToList()
        };
    }
}
