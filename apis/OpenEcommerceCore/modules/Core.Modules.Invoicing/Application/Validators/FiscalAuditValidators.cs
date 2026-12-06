using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Queries;
using FluentValidation;

namespace Core.Modules.Invoicing.Application.Validators;

public class AuditFiscalDocumentCommandValidator : AbstractValidator<AuditFiscalDocumentCommand>
{
    public AuditFiscalDocumentCommandValidator()
    {
        RuleFor(x => x.FiscalInvoiceId).NotEmpty().WithMessage("FiscalInvoiceId is required.");
    }
}

public class AnalyzeFiscalDocumentCommandValidator : AbstractValidator<AnalyzeFiscalDocumentCommand>
{
    public AnalyzeFiscalDocumentCommandValidator()
    {
        RuleFor(x => x.DocumentContent).NotEmpty().WithMessage("DocumentContent cannot be empty.");
    }
}

public class GetFiscalInvoiceAuditsQueryValidator : AbstractValidator<GetFiscalInvoiceAuditsQuery>
{
    public GetFiscalInvoiceAuditsQueryValidator()
    {
        RuleFor(x => x.FiscalInvoiceId).NotEmpty().WithMessage("FiscalInvoiceId is required.");
    }
}
