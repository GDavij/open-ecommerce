using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;

/// <summary>
/// Data transfer object carrying audited fiscal document verification details.
/// </summary>
public record FiscalDocumentAuditedDto
{
    public Guid AuditId { get; init; }
    public Guid FiscalInvoiceId { get; init; }
    public string AccessKey { get; init; } = string.Empty;
    public decimal TotalAmountExtracted { get; init; }
    public decimal TotalTaxExtracted { get; init; }
    public decimal ConfidenceScore { get; init; }
    public string Status { get; init; } = string.Empty;
    public string Provider { get; init; } = string.Empty;
    public bool IsReconciled { get; init; }
    public string? DiscrepancyNotes { get; init; }
    public DateTime AuditedAt { get; init; }
}
