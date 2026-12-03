using Core.Modules.Invoicing.Domain.Enums;

namespace Core.Modules.Invoicing.Domain.Models;

public record FiscalValidationRuleReport(
    string RuleCode,
    string RuleName,
    FiscalRuleSeverity Severity,
    bool Passed,
    string Details);
