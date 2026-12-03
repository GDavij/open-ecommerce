using System;

namespace Core.Modules.Invoicing.Application.Commands;

/// <summary>
/// Command to analyze and audit a fiscal document (DANFE OCR or structured text) against an issued fiscal invoice.
/// </summary>
public record AuditFiscalDocumentCommand(
    Guid FiscalInvoiceId,
    string? DocumentContent,
    string? ProviderName);
