namespace ScenarioControl;

/// <summary>
/// Local scenario doubles for payment, logistics, and approval.
/// They answer from a database row or a feature flag and do not call a provider.
/// </summary>
public static class ScenarioServices
{
    public const string Payment = "payment";
    public const string Logistics = "logistics";
    public const string Approval = "approval";

    public const string PaymentHeader = "X-Open-Ecommerce-Flag-Payment";
    public const string LogisticsHeader = "X-Open-Ecommerce-Flag-Logistics";
    public const string ApprovalHeader = "X-Open-Ecommerce-Flag-Approval";
    public const string ForwardedFlagHeader = "X-Open-Ecommerce-Scenario-Flag";

    public const string PaymentClient = "payment-double";
    public const string LogisticsClient = "logistics-double";
    public const string ApprovalClient = "approval-double";

    public const string PaymentFlagVariable = "OPEN_ECOMMERCE_FLAG_PAYMENT";
    public const string LogisticsFlagVariable = "OPEN_ECOMMERCE_FLAG_LOGISTICS";
    public const string ApprovalFlagVariable = "OPEN_ECOMMERCE_FLAG_APPROVAL";

    public static string HeaderName(string service) => service switch
    {
        Payment => PaymentHeader,
        Logistics => LogisticsHeader,
        Approval => ApprovalHeader,
        _ => throw new ArgumentOutOfRangeException(nameof(service), service, "Unknown scenario service.")
    };

    public static string FlagVariable(string service) => service switch
    {
        Payment => PaymentFlagVariable,
        Logistics => LogisticsFlagVariable,
        Approval => ApprovalFlagVariable,
        _ => throw new ArgumentOutOfRangeException(nameof(service), service, "Unknown scenario service.")
    };

    public static string ClientName(string service) => service switch
    {
        Payment => PaymentClient,
        Logistics => LogisticsClient,
        Approval => ApprovalClient,
        _ => throw new ArgumentOutOfRangeException(nameof(service), service, "Unknown scenario service.")
    };
}
