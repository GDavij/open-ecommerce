namespace Core.Modules.Invoicing.Domain.Contracts.Services;

public interface INfeAccessKeyGenerator
{
    string GenerateAccessKey(string state, DateTime issuedAt, string issuerCnpj, int series, long invoiceNumber);
    int CalculateCheckDigit(string keyWithoutCheckDigit);
}
