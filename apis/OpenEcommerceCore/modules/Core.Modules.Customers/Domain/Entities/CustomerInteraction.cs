using System;
using Core.Modules.Customers.Domain.Enums;
using Core.Modules.Customers.Domain.Exceptions;

namespace Core.Modules.Customers.Domain.Entities;

internal class CustomerInteraction
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = default!;
    public Guid? StaffCollaboratorId { get; private set; }
    public string StaffName { get; private set; } = default!;
    public CustomerInteractionType Type { get; private set; }
    public string Notes { get; private set; } = default!;
    public DateTime CreatedAt { get; init; }

    private CustomerInteraction()
    {
    }

    public static CustomerInteraction Create(
        Guid customerId,
        Guid? staffCollaboratorId,
        string staffName,
        CustomerInteractionType type,
        string notes,
        DateTime? createdAt = null)
    {
        if (string.IsNullOrWhiteSpace(staffName))
            throw new InvalidCustomerException("Staff name cannot be empty.");
        if (string.IsNullOrWhiteSpace(notes))
            throw new InvalidCustomerException("Interaction notes cannot be empty.");

        return new CustomerInteraction
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            StaffCollaboratorId = staffCollaboratorId,
            StaffName = staffName.Trim(),
            Type = type,
            Notes = notes.Trim(),
            CreatedAt = createdAt ?? DateTime.UtcNow
        };
    }
}
