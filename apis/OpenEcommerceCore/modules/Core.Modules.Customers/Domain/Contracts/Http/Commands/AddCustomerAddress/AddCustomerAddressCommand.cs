using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Enums;

namespace Core.Modules.Customers.Domain.Contracts.Http.Commands.AddCustomerAddress;

public record AddCustomerAddressCommand
{
    public Guid UserId { get; init; }
    public CustomerAddressType Type { get; init; } = CustomerAddressType.Shipping;
    public string Street { get; init; } = default!;
    public string Neighbourhood { get; init; } = default!;
    public string State { get; init; } = default!;
    public int ZipCode { get; init; }
    public bool IsDefault { get; init; }
}

public interface IAddCustomerAddressCommandHandler
{
    Task<CustomerAddressResponse> Handle(AddCustomerAddressCommand request, CancellationToken cancellationToken);
}
