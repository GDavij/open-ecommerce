using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Core.Modules.Finance.Infrastructure.Persistence;

public interface IFinanceContext
{
    DbSet<Budget> Budgets { get; set; }
    DbSet<PurchaseAuthorization> PurchaseAuthorizations { get; set; }
    DbSet<VendorInvoice> VendorInvoices { get; set; }
    DbSet<TaxSettlementGuide> TaxSettlementGuides { get; set; }
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
