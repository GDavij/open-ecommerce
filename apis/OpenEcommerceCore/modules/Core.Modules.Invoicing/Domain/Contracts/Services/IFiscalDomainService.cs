using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Models;

namespace Core.Modules.Invoicing.Domain.Contracts.Services;

public interface IFiscalDomainService
{
    FiscalValidationResult ValidateDocument(
        ExtractedFiscalDocument extracted,
        FiscalInvoice? existingInvoice = null);

    bool VerifyAccessKeyChecksum(string accessKey);

    bool VerifyTaxId(string taxId);

    bool VerifyTaxHarmony(decimal icms, decimal pis, decimal cofins, decimal totalTax, decimal tolerance = 0.05m);
}
