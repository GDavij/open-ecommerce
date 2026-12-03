using System;
using System.Collections.Generic;
using Core.Modules.Stock.Domain.Enums;
using Core.Modules.Stock.Domain.Exceptions.Product;

namespace Core.Modules.Stock.Domain.Entities.RestockOrder;

internal class RestockOrder
{
    public Guid Id { get; init; }
    public Guid SupplierId { get; private set; }
    public RestockOrderStatus Status { get; private set; }
    public decimal TotalExpectedCost { get; private set; }
    public List<RestockOrderItem> Items { get; private set; } = new();
    public List<RestockOrderMessage> Messages { get; private set; } = new();
    public DateTime CreatedAt { get; init; }
    public DateTime LastUpdate { get; private set; }
    public DateTime? FulfilledAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    private RestockOrder()
    {
    }

    public static RestockOrder Create(Guid supplierId, List<RestockOrderItem> items, decimal totalExpectedCost, DateTime createdAt)
    {
        return new RestockOrder
        {
            Id = Guid.NewGuid(),
            SupplierId = supplierId,
            Status = RestockOrderStatus.PendingFinancialApproval,
            TotalExpectedCost = totalExpectedCost,
            Items = items,
            CreatedAt = createdAt,
            LastUpdate = createdAt
        };
    }

    public void Approve(DateTime approvedAt)
    {
        if (Status != RestockOrderStatus.PendingFinancialApproval)
            throw new InvalidProductException($"Cannot approve restock order in status '{Status}'.");

        Status = RestockOrderStatus.ApprovedForFulfillment;
        LastUpdate = approvedAt;
    }

    public void Deny(string reason, DateTime deniedAt)
    {
        if (Status != RestockOrderStatus.PendingFinancialApproval)
            throw new InvalidProductException($"Cannot deny restock order in status '{Status}'.");

        Status = RestockOrderStatus.RejectedByFinance;
        LastUpdate = deniedAt;
    }

    public void SendDemandMessage(Guid collaboratorId, string sector, string content, DateTime sentAt)
    {
        if (Status == RestockOrderStatus.Cancelled || Status == RestockOrderStatus.RejectedByFinance)
            throw new InvalidProductException($"Cannot send message for order in status '{Status}'.");

        var message = RestockOrderMessage.Create(Id, collaboratorId, sector, content, sentAt);
        Messages.Add(message);

        if (Status == RestockOrderStatus.ApprovedForFulfillment)
        {
            Status = RestockOrderStatus.DemandSentToSupplier;
        }

        LastUpdate = sentAt;
    }

    public void ReceiveShipment(DateTime fulfilledAt)
    {
        if (Status != RestockOrderStatus.ApprovedForFulfillment && Status != RestockOrderStatus.DemandSentToSupplier)
            throw new InvalidProductException($"Cannot receive shipment for restock order in status '{Status}'.");

        Status = RestockOrderStatus.Fulfilled;
        FulfilledAt = fulfilledAt;
        LastUpdate = fulfilledAt;
    }

    public void Cancel(DateTime cancelledAt)
    {
        if (Status != RestockOrderStatus.PendingFinancialApproval)
            throw new InvalidProductException($"Cannot cancel restock order once processed beyond '{Status}'.");

        Status = RestockOrderStatus.Cancelled;
        CancelledAt = cancelledAt;
        LastUpdate = cancelledAt;
    }
}
