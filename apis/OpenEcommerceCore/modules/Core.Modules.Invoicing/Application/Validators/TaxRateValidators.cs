using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Queries;
using FluentValidation;

namespace Core.Modules.Invoicing.Application.Validators;

public class SyncAnnualTaxRatesCommandValidator : AbstractValidator<SyncAnnualTaxRatesCommand>
{
    public SyncAnnualTaxRatesCommandValidator()
    {
        RuleFor(x => x.Year)
            .InclusiveBetween(2020, 2050)
            .WithMessage("Year must be between 2020 and 2050.");
    }
}

public class GetStateTaxRatesQueryValidator : AbstractValidator<GetStateTaxRatesQuery>
{
    public GetStateTaxRatesQueryValidator()
    {
        When(x => x.Year.HasValue, () =>
        {
            RuleFor(x => x.Year!.Value)
                .InclusiveBetween(2020, 2050)
                .WithMessage("Year must be between 2020 and 2050.");
        });
    }
}
