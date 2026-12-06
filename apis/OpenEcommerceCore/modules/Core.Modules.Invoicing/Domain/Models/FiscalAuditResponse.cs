using System;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Enums;

namespace Core.Modules.Invoicing.Domain.Models;

public record FiscalAuditResponse(
    Guid Id,
    Guid FiscalInvoiceId,
    DateTime AuditedAt,
    string ProviderName,
    string DocumentType,
    string AccessKeyExtracted,
    decimal TotalAmountExtracted,
    decimal TotalTaxExtracted,
    decimal IcmsExtracted,
    decimal PisExtracted,
    decimal CofinsExtracted,
    decimal ConfidenceScore,
    FiscalAuditStatus Status,
    string? DiscrepancyNotes,
    bool IsReconciled
)
{
    public static FiscalAuditResponse FromEntity(FiscalAudit audit)
    {
        return new FiscalAuditResponse(
            audit.Id,
            audit.FiscalInvoiceId,
            audit.AuditedAt,
            audit.ProviderName,
            audit.DocumentType,
            audit.AccessKeyExtracted,
            audit.TotalAmountExtracted,
            audit.TotalTaxExtracted,
            audit.IcmsExtracted,
            audit.PisExtracted,
            audit.CofinsExtracted,
            audit.ConfidenceScore,
            audit.Status,
            audit.DiscrepancyNotes,
            audit.IsReconciled);
    }
}
