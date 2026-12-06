using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Models;

namespace Core.Modules.Customers.Domain.Contracts.Http.Queries.GetCustomerProfile;

public record GetCustomerProfileQuery
{
    public Guid UserId { get; init; }
}

public interface IGetCustomerProfileQueryHandler
{
    Task<CustomerProfileResponse> Handle(GetCustomerProfileQuery request, CancellationToken cancellationToken);
}
