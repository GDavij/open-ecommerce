using System;

namespace Core.Modules.Invoicing.Application.Queries;

/// <summary>
/// Query to retrieve historical AI audit logs and reconciliation results for a fiscal invoice.
/// </summary>
public record GetFiscalInvoiceAuditsQuery(Guid FiscalInvoiceId);
