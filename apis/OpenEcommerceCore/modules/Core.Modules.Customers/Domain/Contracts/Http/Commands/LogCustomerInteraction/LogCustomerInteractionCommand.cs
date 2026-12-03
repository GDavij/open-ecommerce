using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Enums;

namespace Core.Modules.Customers.Domain.Contracts.Http.Commands.LogCustomerInteraction;

public record LogCustomerInteractionCommand
{
    public Guid CustomerId { get; init; }
    public Guid? StaffCollaboratorId { get; init; }
    public string StaffName { get; init; } = default!;
    public CustomerInteractionType Type { get; init; } = CustomerInteractionType.Note;
    public string Notes { get; init; } = default!;
}

public interface ILogCustomerInteractionCommandHandler
{
    Task<CustomerInteractionResponse> Handle(LogCustomerInteractionCommand request, CancellationToken cancellationToken);
}
