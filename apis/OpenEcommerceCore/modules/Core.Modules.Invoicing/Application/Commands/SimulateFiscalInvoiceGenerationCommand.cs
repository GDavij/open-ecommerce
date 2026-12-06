using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Application.Commands;

public record SimulateFiscalInvoiceGenerationCommand(
    ShipperDeclaration Shipper,
    ReceiverDeclaration Receiver);
