using Core.Modules.Invoicing.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Invoicing.Infrastructure.Persistence;

public interface IInvoicingContext
{
    DbSet<FiscalInvoice> FiscalInvoices { get; set; }
    DbSet<FiscalInvoiceItem> FiscalInvoiceItems { get; set; }
    DbSet<StateTaxRate> StateTaxRates { get; set; }
    DbSet<FiscalAudit> FiscalAudits { get; set; }
    DbSet<ShipperReceiverFiscalValidation> ShipperReceiverFiscalValidations { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
