using System.Collections.Generic;
using Core.Modules.Invoicing.Domain.Enums;

namespace Core.Modules.Invoicing.Domain.Models;

public record FiscalValidationResult(
    bool IsValid,
    FiscalAuditStatus Status,
    decimal CompositeConfidence,
    string SummaryNotes,
    IReadOnlyList<FiscalValidationRuleReport> Rules);
