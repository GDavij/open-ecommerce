using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Enums;

namespace Core.Modules.Invoicing.Domain.Models;

public record FiscalInvoiceResponse(
    Guid Id,
    Guid OrderId,
    int Series,
    long InvoiceNumber,
    string AccessKey,
    string? SefazProtocol,
    FiscalInvoiceStatus Status,
    decimal TotalAmount,
    decimal TotalTaxAmount,
    string OriginState,
    string DestinationState,
    string CustomerTaxId,
    string CustomerName,
    DateTime IssuedAt,
    DateTime? AuthorizedAt,
    string? CancellationReason,
    TaxBreakdownResponse TaxBreakdown,
    IReadOnlyCollection<FiscalInvoiceItemResponse> Items
)
{
    public static FiscalInvoiceResponse FromEntity(FiscalInvoice invoice)
    {
        return new FiscalInvoiceResponse(
            invoice.Id,
            invoice.OrderId,
            invoice.Series,
            invoice.InvoiceNumber,
            invoice.AccessKey,
            invoice.SefazProtocol,
            invoice.Status,
            invoice.TotalAmount,
            invoice.TotalTaxAmount,
            invoice.OriginState,
            invoice.DestinationState,
            invoice.CustomerTaxId,
            invoice.CustomerName,
            invoice.IssuedAt,
            invoice.AuthorizedAt,
            invoice.CancellationReason,
            new TaxBreakdownResponse(
                invoice.TaxBreakdown.IcmsTotal,
                invoice.TaxBreakdown.PisTotal,
                invoice.TaxBreakdown.CofinsTotal,
                invoice.TaxBreakdown.DifalTotal,
                invoice.TaxBreakdown.TotalTaxes,
                invoice.TaxBreakdown.EffectiveRate
            ),
            invoice.Items.Select(item => new FiscalInvoiceItemResponse(
                item.Id,
                item.ProductId,
                item.ProductName,
                item.Ncm,
                item.Quantity,
                item.UnitPrice,
                item.TotalPrice,
                item.IcmsRate,
                item.IcmsAmount,
                item.PisRate,
                item.PisAmount,
                item.CofinsRate,
                item.CofinsAmount
            )).ToList()
        );
    }
}
