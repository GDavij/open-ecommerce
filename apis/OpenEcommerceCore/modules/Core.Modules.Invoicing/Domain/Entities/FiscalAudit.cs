using System;
using Core.Modules.Invoicing.Domain.Enums;

namespace Core.Modules.Invoicing.Domain.Entities;

public class FiscalAudit
{
    public Guid Id { get; private set; }
    public Guid FiscalInvoiceId { get; private set; }
    public DateTime AuditedAt { get; private set; }
    public string ProviderName { get; private set; } = string.Empty;
    public string DocumentType { get; private set; } = "NFe_DANFE";
    public string AccessKeyExtracted { get; private set; } = string.Empty;
    public decimal TotalAmountExtracted { get; private set; }
    public decimal TotalTaxExtracted { get; private set; }
    public decimal IcmsExtracted { get; private set; }
    public decimal PisExtracted { get; private set; }
    public decimal CofinsExtracted { get; private set; }
    public decimal ConfidenceScore { get; private set; }
    public FiscalAuditStatus Status { get; private set; }
    public string? DiscrepancyNotes { get; private set; }
    public bool IsReconciled { get; private set; }

    private FiscalAudit() { }

    public static FiscalAudit Create(
        Guid fiscalInvoiceId,
        string providerName,
        string documentType,
        string accessKeyExtracted,
        decimal totalAmountExtracted,
        decimal totalTaxExtracted,
        decimal icmsExtracted,
        decimal pisExtracted,
        decimal cofinsExtracted,
        decimal confidenceScore,
        FiscalAuditStatus status,
        string? discrepancyNotes,
        bool isReconciled)
    {
        return new FiscalAudit
        {
            Id = Guid.NewGuid(),
            FiscalInvoiceId = fiscalInvoiceId,
            AuditedAt = DateTime.UtcNow,
            ProviderName = providerName,
            DocumentType = documentType,
            AccessKeyExtracted = accessKeyExtracted,
            TotalAmountExtracted = totalAmountExtracted,
            TotalTaxExtracted = totalTaxExtracted,
            IcmsExtracted = icmsExtracted,
            PisExtracted = pisExtracted,
            CofinsExtracted = cofinsExtracted,
            ConfidenceScore = confidenceScore,
            Status = status,
            DiscrepancyNotes = discrepancyNotes,
            IsReconciled = isReconciled
        };
    }
}
