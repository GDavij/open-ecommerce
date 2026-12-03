using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Application.Commands;

public record IssueFiscalInvoiceItemDto(
    Guid ProductId,
    string ProductName,
    string Ncm,
    int Quantity,
    decimal UnitPrice
);

public record IssueFiscalInvoiceCommand(
    Guid OrderId,
    string OriginState,
    string DestinationState,
    string CustomerTaxId,
    string CustomerName,
    string IssuerCnpj,
    IReadOnlyList<IssueFiscalInvoiceItemDto> Items
);
