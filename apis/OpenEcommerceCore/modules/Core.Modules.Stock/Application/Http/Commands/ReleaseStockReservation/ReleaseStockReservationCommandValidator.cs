using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReleaseStockReservation;
using FluentValidation;

namespace Core.Modules.Stock.Application.Http.Commands.ReleaseStockReservation;

public class ReleaseStockReservationCommandValidator : AbstractValidator<ReleaseStockReservationCommand>
{
    public ReleaseStockReservationCommandValidator()
    {
        RuleFor(x => x.ReservationId)
            .NotEmpty()
            .WithMessage("Reservation ID is required.");

        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");
    }
}
