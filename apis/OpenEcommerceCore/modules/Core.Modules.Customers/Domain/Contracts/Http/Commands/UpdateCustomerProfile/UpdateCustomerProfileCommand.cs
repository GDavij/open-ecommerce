using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Models;

namespace Core.Modules.Customers.Domain.Contracts.Http.Commands.UpdateCustomerProfile;

public record UpdateCustomerProfileCommand
{
    public Guid UserId { get; init; }
    public string Name { get; init; } = default!;
    public string? Phone { get; init; }
}

public interface IUpdateCustomerProfileCommandHandler
{
    Task<CustomerProfileResponse> Handle(UpdateCustomerProfileCommand request, CancellationToken cancellationToken);
}
