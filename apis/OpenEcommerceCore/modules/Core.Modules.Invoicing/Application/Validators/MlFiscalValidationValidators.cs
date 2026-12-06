using Core.Modules.Invoicing.Application.Commands;
using FluentValidation;

namespace Core.Modules.Invoicing.Application.Validators;

public class SimulateFiscalInvoiceGenerationCommandValidator : AbstractValidator<SimulateFiscalInvoiceGenerationCommand>
{
    public SimulateFiscalInvoiceGenerationCommandValidator()
    {
        RuleFor(x => x.Shipper).NotNull().WithMessage("Shipper declaration is required.");
        RuleFor(x => x.Shipper.ShipperTaxId).NotEmpty().WithMessage("ShipperTaxId is required.");
        RuleFor(x => x.Shipper.OriginState).NotEmpty().Length(2).WithMessage("OriginState must be a 2-letter state code.");
        RuleFor(x => x.Receiver).NotNull().WithMessage("Receiver declaration is required.");
        RuleFor(x => x.Receiver.ReceiverTaxId).NotEmpty().WithMessage("ReceiverTaxId is required.");
        RuleFor(x => x.Receiver.DestinationState).NotEmpty().Length(2).WithMessage("DestinationState must be a 2-letter state code.");
    }
}

public class ValidateShipperReceiverCommandValidator : AbstractValidator<ValidateShipperReceiverCommand>
{
    public ValidateShipperReceiverCommandValidator()
    {
        RuleFor(x => x.Shipper).NotNull().WithMessage("Shipper declaration is required.");
        RuleFor(x => x.Shipper.ShipperTaxId).NotEmpty().WithMessage("ShipperTaxId is required.");
        RuleFor(x => x.Shipper.OriginState).NotEmpty().Length(2).WithMessage("OriginState must be a 2-letter state code.");
        RuleFor(x => x.Receiver).NotNull().WithMessage("Receiver declaration is required.");
        RuleFor(x => x.Receiver.ReceiverTaxId).NotEmpty().WithMessage("ReceiverTaxId is required.");
        RuleFor(x => x.Receiver.DestinationState).NotEmpty().Length(2).WithMessage("DestinationState must be a 2-letter state code.");
    }
}
