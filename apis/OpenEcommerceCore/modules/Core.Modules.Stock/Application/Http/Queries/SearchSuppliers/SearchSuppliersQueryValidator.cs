using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchSuppliers;
using FluentValidation;

namespace Core.Modules.Stock.Application.Http.Queries.SearchSuppliers;

public class SearchSuppliersQueryValidator : AbstractValidator<SearchSuppliersQuery>
{
    public SearchSuppliersQueryValidator()
    {
        RuleFor(q => q.Page)
            .GreaterThan(0).WithMessage("Page number must be positive");
    }
}
