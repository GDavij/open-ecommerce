namespace Core.Modules.Invoicing.Domain.Enums;

public enum FiscalAuditStatus
{
    VerifiedMatch = 1,
    DiscrepancyDetected = 2,
    SuspectedFraudOrInvalidKey = 3,
    AnomalousTaxRate = 4
}
