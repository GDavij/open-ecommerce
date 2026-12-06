using System;

namespace Core.Modules.Invoicing.Domain.Entities;

public class FiscalInvoiceItem
{
    public Guid Id { get; private set; }
    public Guid FiscalInvoiceId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public string Ncm { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice { get; private set; }
    public decimal IcmsRate { get; private set; }
    public decimal IcmsAmount { get; private set; }
    public decimal PisRate { get; private set; }
    public decimal PisAmount { get; private set; }
    public decimal CofinsRate { get; private set; }
    public decimal CofinsAmount { get; private set; }

    private FiscalInvoiceItem() { }

    public static FiscalInvoiceItem Create(
        Guid fiscalInvoiceId,
        Guid productId,
        string productName,
        string ncm,
        int quantity,
        decimal unitPrice,
        decimal icmsRate,
        decimal pisRate,
        decimal cofinsRate)
    {
        var totalPrice = quantity * unitPrice;
        return new FiscalInvoiceItem
        {
            Id = Guid.NewGuid(),
            FiscalInvoiceId = fiscalInvoiceId,
            ProductId = productId,
            ProductName = productName,
            Ncm = ncm,
            Quantity = quantity,
            UnitPrice = unitPrice,
            TotalPrice = totalPrice,
            IcmsRate = icmsRate,
            IcmsAmount = Math.Round(totalPrice * (icmsRate / 100m), 2),
            PisRate = pisRate,
            PisAmount = Math.Round(totalPrice * (pisRate / 100m), 2),
            CofinsRate = cofinsRate,
            CofinsAmount = Math.Round(totalPrice * (cofinsRate / 100m), 2)
        };
    }
}
