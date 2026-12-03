using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Queries;
using FluentValidation;

namespace Core.Modules.Invoicing.Application.Validators;

public class IssueFiscalInvoiceCommandValidator : AbstractValidator<IssueFiscalInvoiceCommand>
{
    public IssueFiscalInvoiceCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().WithMessage("OrderId is required.");
        RuleFor(x => x.OriginState).NotEmpty().Length(2).WithMessage("OriginState must be a 2-letter state code.");
        RuleFor(x => x.DestinationState).NotEmpty().Length(2).WithMessage("DestinationState must be a 2-letter state code.");
        RuleFor(x => x.CustomerTaxId).NotEmpty().WithMessage("CustomerTaxId is required.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.IssuerCnpj).NotEmpty().WithMessage("IssuerCnpj is required.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("At least one item is required.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.ProductName).NotEmpty().MaximumLength(200);
            item.RuleFor(i => i.Ncm).NotEmpty().MaximumLength(10);
            item.RuleFor(i => i.Quantity).GreaterThan(0);
            item.RuleFor(i => i.UnitPrice).GreaterThan(0);
        });
    }
}

public class TransmitFiscalInvoiceCommandValidator : AbstractValidator<TransmitFiscalInvoiceCommand>
{
    public TransmitFiscalInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceId).NotEmpty().WithMessage("InvoiceId is required.");
    }
}

public class GetFiscalInvoiceByIdQueryValidator : AbstractValidator<GetFiscalInvoiceByIdQuery>
{
    public GetFiscalInvoiceByIdQueryValidator()
    {
        RuleFor(x => x.InvoiceId).NotEmpty().WithMessage("InvoiceId is required.");
    }
}
