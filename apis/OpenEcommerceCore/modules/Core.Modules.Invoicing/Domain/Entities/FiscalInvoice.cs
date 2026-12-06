using System;
using System.Collections.Generic;
using Core.Modules.Invoicing.Domain.Enums;

namespace Core.Modules.Invoicing.Domain.Entities;

public class FiscalInvoice
{
    private readonly List<FiscalInvoiceItem> _items = new();

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public int Series { get; private set; }
    public long InvoiceNumber { get; private set; }
    public string AccessKey { get; private set; } = string.Empty;
    public string? SefazProtocol { get; private set; }
    public FiscalInvoiceStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public decimal TotalTaxAmount { get; private set; }
    public string OriginState { get; private set; } = "SP";
    public string DestinationState { get; private set; } = string.Empty;
    public string CustomerTaxId { get; private set; } = string.Empty;
    public string CustomerName { get; private set; } = string.Empty;
    public TaxBreakdown TaxBreakdown { get; private set; } = null!;
    public DateTime IssuedAt { get; private set; }
    public DateTime? AuthorizedAt { get; private set; }
    public string? CancellationReason { get; private set; }

    public IReadOnlyCollection<FiscalInvoiceItem> Items => _items.AsReadOnly();

    private FiscalInvoice() { }

    public static FiscalInvoice Create(
        Guid orderId,
        int series,
        long invoiceNumber,
        string accessKey,
        string originState,
        string destinationState,
        string customerTaxId,
        string customerName,
        decimal totalAmount,
        TaxBreakdown taxBreakdown)
    {
        return new FiscalInvoice
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            Series = series,
            InvoiceNumber = invoiceNumber,
            AccessKey = accessKey,
            OriginState = originState.ToUpperInvariant(),
            DestinationState = destinationState.ToUpperInvariant(),
            CustomerTaxId = customerTaxId,
            CustomerName = customerName,
            TotalAmount = totalAmount,
            TotalTaxAmount = taxBreakdown.TotalTaxes,
            TaxBreakdown = taxBreakdown,
            Status = FiscalInvoiceStatus.PendingAuthorization,
            IssuedAt = DateTime.UtcNow
        };
    }

    public void AddItem(FiscalInvoiceItem item)
    {
        _items.Add(item);
    }

    public void Authorize(string sefazProtocol)
    {
        if (Status != FiscalInvoiceStatus.PendingAuthorization)
            throw new InvalidOperationException($"Cannot authorize invoice in status {Status}.");

        SefazProtocol = sefazProtocol;
        Status = FiscalInvoiceStatus.Authorized;
        AuthorizedAt = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        Status = FiscalInvoiceStatus.Rejected;
        CancellationReason = reason;
    }

    public void Cancel(string reason)
    {
        if (Status != FiscalInvoiceStatus.Authorized)
            throw new InvalidOperationException("Only authorized invoices can be cancelled.");

        Status = FiscalInvoiceStatus.Cancelled;
        CancellationReason = reason;
    }
}
