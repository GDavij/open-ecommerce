using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Models;

namespace Core.Modules.Customers.Domain.Contracts.Http.Queries.ListCustomerAddresses;

public record ListCustomerAddressesQuery
{
    public Guid UserId { get; init; }
}

public interface IListCustomerAddressesQueryHandler
{
    Task<List<CustomerAddressResponse>> Handle(ListCustomerAddressesQuery request, CancellationToken cancellationToken);
}
