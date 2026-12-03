using System;
using System.Collections.Generic;

namespace Core.Modules.Shared.Domain.Constants;

/// <summary>
/// Realm roles from the local Keycloak profile, plus the createable Driver role.
/// </summary>
public static class BuiltInRoles
{
    public const string Administrator = "Administrator";
    public const string Executive = "Executive";
    public const string LogisticsManager = "LogisticsManager";
    public const string FiscalManager = "FiscalManager";
    public const string Customer = "Customer";
    public const string BillingManager = "BillingManager";
    public const string Developer = "Developer";

    public const string StockManager = "StockManager";
    public const string FinanceManager = "FinanceManager";
    public const string HRManager = "HRManager";
    public const string CustomerManager = "CustomerManager";
    public const string Auditor = "Auditor";
    public const string Staff = "Staff";
    public const string Driver = "Driver";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Administrator,
        Executive,
        LogisticsManager,
        FiscalManager,
        Customer,
        BillingManager,
        Developer,

        StockManager,
        FinanceManager,
        HRManager,
        CustomerManager,
        Auditor,
        Staff,
        Driver
    };

    public static bool IsKnown(string? role) =>
        !string.IsNullOrWhiteSpace(role) && All.Contains(role);
}
