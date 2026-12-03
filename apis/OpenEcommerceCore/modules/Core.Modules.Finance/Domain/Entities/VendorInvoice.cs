using System;
using Core.Modules.Finance.Domain.Enums;
using Core.Modules.Finance.Domain.Exceptions;

namespace Core.Modules.Finance.Domain.Entities;

public class VendorInvoice
{
    public Guid Id { get; init; }
    public Guid SupplierId { get; private set; }
    public string SupplierName { get; private set; } = default!;
    public Guid? RestockOrderId { get; private set; }
    public string InvoiceNumber { get; private set; } = default!;
    public decimal Amount { get; private set; }
    public DateTime IssueDate { get; private set; }
    public DateTime DueDate { get; private set; }
    public InvoiceStatus Status { get; private set; } = InvoiceStatus.Pending;
    public DateTime? PaymentDate { get; private set; }
    public string? PaymentReference { get; private set; }
    public DateTime CreatedAt { get; init; }

    private VendorInvoice()
    {
    }

    public static VendorInvoice Create(
        Guid supplierId,
        string supplierName,
        Guid? restockOrderId,
        string invoiceNumber,
        decimal amount,
        DateTime issueDate,
        DateTime dueDate)
    {
        if (string.IsNullOrWhiteSpace(supplierName))
            throw new InvalidFinanceOperationException("Supplier name cannot be empty.");
        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new InvalidFinanceOperationException("Invoice number cannot be empty.");
        if (amount <= 0)
            throw new InvalidFinanceOperationException("Invoice amount must be greater than zero.");

        return new VendorInvoice
        {
            Id = Guid.NewGuid(),
            SupplierId = supplierId,
            SupplierName = supplierName.Trim(),
            RestockOrderId = restockOrderId,
            InvoiceNumber = invoiceNumber.Trim(),
            Amount = amount,
            IssueDate = issueDate,
            DueDate = dueDate,
            Status = InvoiceStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Pay(string paymentReference, DateTime paidAtUtc)
    {
        if (Status == InvoiceStatus.Paid)
            throw new InvalidFinanceOperationException("Invoice is already paid.");

        Status = InvoiceStatus.Paid;
        PaymentReference = paymentReference.Trim();
        PaymentDate = paidAtUtc;
    }
}
