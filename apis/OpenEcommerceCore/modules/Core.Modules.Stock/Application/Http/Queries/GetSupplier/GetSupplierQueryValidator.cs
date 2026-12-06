using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetSupplier;
using FluentValidation;

namespace Core.Modules.Stock.Application.Http.Queries.GetSupplier;

public class GetSupplierQueryValidator : AbstractValidator<GetSupplierQuery>
{
    public GetSupplierQueryValidator()
    {
        RuleFor(q => q.Id)
            .NotEmpty().WithMessage("Supplier ID must not be empty");
    }
}
