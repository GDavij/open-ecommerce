using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Contracts.Http.Queries;
using FluentValidation;

namespace Core.Modules.Shipping.Application.Validators;

public class RegisterDeviceSubscriptionCommandValidator : AbstractValidator<RegisterDeviceSubscriptionCommand>
{
    public RegisterDeviceSubscriptionCommandValidator()
    {
        RuleFor(x => x.Endpoint).NotEmpty().MaximumLength(2048);
        RuleFor(x => x.P256dh).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Auth).NotEmpty().MaximumLength(255);
        RuleFor(x => x.TrackingNumber).NotEmpty().MaximumLength(32);
    }
}

public class DispatchShipmentCommandValidator : AbstractValidator<DispatchShipmentCommand>
{
    public DispatchShipmentCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().WithMessage("OrderId is required.");
        RuleFor(x => x.CarrierName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Street).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Number).NotEmpty().MaximumLength(20);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().Length(2);
        RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);
    }
}

public class RecordWaypointCommandValidator : AbstractValidator<RecordWaypointCommand>
{
    public RecordWaypointCommandValidator()
    {
        RuleFor(x => x.ShipmentId).NotEmpty();
        RuleFor(x => x.Latitude).InclusiveBetween(-90.0, 90.0);
        RuleFor(x => x.Longitude).InclusiveBetween(-180.0, 180.0);
    }
}

public class DeliverShipmentCommandValidator : AbstractValidator<DeliverShipmentCommand>
{
    public DeliverShipmentCommandValidator()
    {
        RuleFor(x => x.ShipmentId).NotEmpty();
        RuleFor(x => x.VerificationCode).NotEmpty().Length(6).WithMessage("A 6-digit delivery verification code from the customer is required.");
    }
}

public class VerifyShipmentFiscalIntakeCommandValidator : AbstractValidator<VerifyShipmentFiscalIntakeCommand>
{
    public VerifyShipmentFiscalIntakeCommandValidator()
    {
        RuleFor(x => x.ShipmentId).NotEmpty().WithMessage("ShipmentId is required.");
        RuleFor(x => x.DanfeDocumentContent).NotEmpty().WithMessage("DANFE photo, base64 document, or raw text is required for fiscal verification.");
    }
}

public class GetShipmentTrackingQueryValidator : AbstractValidator<GetShipmentTrackingQuery>
{
    public GetShipmentTrackingQueryValidator()
    {
        RuleFor(x => x)
            .Must(q => !string.IsNullOrWhiteSpace(q.TrackingNumber) || (q.ShipmentId.HasValue && q.ShipmentId.Value != System.Guid.Empty))
            .WithMessage("Either TrackingNumber or ShipmentId must be provided.");
    }
}

public class RecordDeliveryFailureCommandValidator : AbstractValidator<RecordDeliveryFailureCommand>
{
    public RecordDeliveryFailureCommandValidator()
    {
        RuleFor(x => x.ShipmentId).NotEmpty();
        RuleFor(x => x.Reason).NotNull().WithMessage("Delivery failure reason is required.");
    }
}

public class CreateDeliveryManifestCommandValidator : AbstractValidator<CreateDeliveryManifestCommand>
{
    public CreateDeliveryManifestCommandValidator()
    {
        RuleFor(x => x.CourierId).NotEmpty();
        RuleFor(x => x.ShipmentIds).NotEmpty().WithMessage("At least one shipment is required to create a delivery manifest.");
    }
}

public class DispatchDeliveryManifestCommandValidator : AbstractValidator<DispatchDeliveryManifestCommand>
{
    public DispatchDeliveryManifestCommandValidator()
    {
        RuleFor(x => x.ManifestId).NotEmpty();
    }
}

public class CompleteManifestStopCommandValidator : AbstractValidator<CompleteManifestStopCommand>
{
    public CompleteManifestStopCommandValidator()
    {
        RuleFor(x => x.ManifestId).NotEmpty();
        RuleFor(x => x.ShipmentId).NotEmpty();
    }
}
