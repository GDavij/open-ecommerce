namespace Core.Modules.Invoicing.Domain.Models;

public record AuditFiscalInvoiceRequest(
    string? DocumentContent = null,
    string? ProviderName = null);
