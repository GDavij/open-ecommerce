using Core.Modules.Invoicing.Domain.Strategies;

namespace Core.Modules.Invoicing.Domain.Contracts.Services;

public interface IBrazilianTaxCalculationService
{
    TaxCalculationResult Calculate(string originState, string destinationState, decimal subtotal);
}
