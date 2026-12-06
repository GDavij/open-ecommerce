using System;
using Core.Modules.Finance.Domain.Enums;
using Core.Modules.Finance.Domain.Exceptions;

namespace Core.Modules.Finance.Domain.Entities;

public class PurchaseAuthorization
{
    public Guid Id { get; init; }
    public Guid RestockOrderId { get; private set; }
    public decimal Amount { get; private set; }
    public Guid? BuyingManagerId { get; private set; }
    public string? BuyingManagerName { get; private set; }
    public AuthorizationStatus Status { get; private set; } = AuthorizationStatus.Pending;
    public string? DenialReason { get; private set; }
    public DateTime CreatedAt { get; init; }
    public DateTime? DecisionDate { get; private set; }

    private PurchaseAuthorization()
    {
    }

    public static PurchaseAuthorization Create(Guid restockOrderId, decimal amount)
    {
        if (amount <= 0)
            throw new InvalidFinanceOperationException("Restock authorization amount must be greater than zero.");

        return new PurchaseAuthorization
        {
            Id = Guid.NewGuid(),
            RestockOrderId = restockOrderId,
            Amount = amount,
            Status = AuthorizationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Approve(Guid managerId, string managerName, DateTime atUtc)
    {
        if (Status != AuthorizationStatus.Pending)
            throw new InvalidFinanceOperationException($"Cannot approve authorization in '{Status}' state.");

        BuyingManagerId = managerId;
        BuyingManagerName = managerName.Trim();
        Status = AuthorizationStatus.Approved;
        DecisionDate = atUtc;
    }

    public void Deny(Guid managerId, string managerName, string reason, DateTime atUtc)
    {
        if (Status != AuthorizationStatus.Pending)
            throw new InvalidFinanceOperationException($"Cannot deny authorization in '{Status}' state.");

        BuyingManagerId = managerId;
        BuyingManagerName = managerName.Trim();
        Status = AuthorizationStatus.Denied;
        DenialReason = reason.Trim();
        DecisionDate = atUtc;
    }
}
