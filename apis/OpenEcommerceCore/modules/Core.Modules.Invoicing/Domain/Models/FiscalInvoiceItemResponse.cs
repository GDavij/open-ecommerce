namespace Core.Modules.Invoicing.Domain.Models;

public record FiscalInvoiceItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string Ncm,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice,
    decimal IcmsRate,
    decimal IcmsAmount,
    decimal PisRate,
    decimal PisAmount,
    decimal CofinsRate,
    decimal CofinsAmount
);
