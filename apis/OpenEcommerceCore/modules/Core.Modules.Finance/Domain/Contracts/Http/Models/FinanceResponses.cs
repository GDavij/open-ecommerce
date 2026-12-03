using System;

namespace Core.Modules.Finance.Domain.Contracts.Http.Models;

public record BudgetResponse
{
    public Guid Id { get; init; }
    public string Sector { get; init; } = default!;
    public int Year { get; init; }
    public int Month { get; init; }
    public decimal AllocatedAmount { get; init; }
    public decimal SpentAmount { get; init; }
    public decimal AvailableAmount { get; init; }
}

public record PurchaseAuthorizationResponse
{
    public Guid Id { get; init; }
    public Guid RestockOrderId { get; init; }
    public decimal Amount { get; init; }
    public Guid? BuyingManagerId { get; init; }
    public string? BuyingManagerName { get; init; }
    public string Status { get; init; } = default!;
    public string? DenialReason { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? DecisionDate { get; init; }
}

public record VendorInvoiceResponse
{
    public Guid Id { get; init; }
    public Guid SupplierId { get; init; }
    public string SupplierName { get; init; } = default!;
    public Guid? RestockOrderId { get; init; }
    public string InvoiceNumber { get; init; } = default!;
    public decimal Amount { get; init; }
    public DateTime IssueDate { get; init; }
    public DateTime DueDate { get; init; }
    public string Status { get; init; } = default!;
    public DateTime? PaymentDate { get; init; }
    public string? PaymentReference { get; init; }
    public DateTime CreatedAt { get; init; }
}
