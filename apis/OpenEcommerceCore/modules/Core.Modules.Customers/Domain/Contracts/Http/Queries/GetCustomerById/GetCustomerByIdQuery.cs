using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Models;

namespace Core.Modules.Customers.Domain.Contracts.Http.Queries.GetCustomerById;

public record GetCustomerByIdQuery
{
    public Guid CustomerId { get; init; }
}

public interface IGetCustomerByIdQueryHandler
{
    Task<CustomerDetailResponse> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken);
}
