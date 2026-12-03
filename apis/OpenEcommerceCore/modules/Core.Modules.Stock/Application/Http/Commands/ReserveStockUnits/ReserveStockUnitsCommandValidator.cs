using Core.Modules.Stock.Domain.Contracts.Http.Commands.ReserveStockUnits;
using FluentValidation;

namespace Core.Modules.Stock.Application.Http.Commands.ReserveStockUnits;

public class ReserveStockUnitsCommandValidator : AbstractValidator<ReserveStockUnitsCommand>
{
    public ReserveStockUnitsCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");
    }
}
