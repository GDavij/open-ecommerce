using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Domain.Contracts.Services;

public interface IMlFiscalValidationService
{
    MlFiscalValidationResult Validate(ShipperDeclaration shipper, ReceiverDeclaration receiver);
    SimulatedFiscalInvoiceResponse SimulateInvoiceGeneration(ShipperDeclaration shipper, ReceiverDeclaration receiver);
}
