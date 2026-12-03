using Core.Modules.Stock.Domain.Contracts.Http.Commands.DecrementStockUnits;
using FluentValidation;

namespace Core.Modules.Stock.Application.Http.Commands.DecrementStockUnits;

public class DecrementStockUnitsCommandValidator : AbstractValidator<DecrementStockUnitsCommand>
{
    public DecrementStockUnitsCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");

        RuleFor(x => x.OrderId)
            .NotEmpty()
            .WithMessage("Order ID is required.");
    }
}
