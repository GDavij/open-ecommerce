using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Application.Commands;

public record ValidateShipperReceiverCommand(
    ShipperDeclaration Shipper,
    ReceiverDeclaration Receiver);
