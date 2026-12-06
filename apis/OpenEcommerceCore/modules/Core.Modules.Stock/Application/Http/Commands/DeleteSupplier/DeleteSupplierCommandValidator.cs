using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteSupplier;
using FluentValidation;

namespace Core.Modules.Stock.Application.Http.Commands.DeleteSupplier;

public class DeleteSupplierCommandValidator : AbstractValidator<DeleteSupplierCommand>
{
    public DeleteSupplierCommandValidator()
    {
        RuleFor(c => c.Id)
            .NotEmpty().WithMessage("Supplier ID must not be empty");
    }
}
