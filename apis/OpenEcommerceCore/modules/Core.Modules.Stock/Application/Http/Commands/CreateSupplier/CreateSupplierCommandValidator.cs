using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateSupplier;
using FluentValidation;

namespace Core.Modules.Stock.Application.Http.Commands.CreateSupplier;

public class CreateSupplierCommandValidator : AbstractValidator<CreateSupplierCommand>
{
    public CreateSupplierCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Supplier name must not be empty")
            .MaximumLength(255).WithMessage("Supplier name must not exceed 255 characters");

        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email must not be empty")
            .EmailAddress().WithMessage("Email must be a valid email address");

        RuleFor(c => c.State)
            .NotEmpty().WithMessage("State must not be empty");

        RuleFor(c => c.ZipCode)
            .GreaterThan(0).WithMessage("Zip code must be positive");

        RuleFor(c => c.Neighbourhood)
            .NotEmpty().WithMessage("Neighbourhood must not be empty");

        RuleFor(c => c.Street)
            .NotEmpty().WithMessage("Street must not be empty");
    }
}
