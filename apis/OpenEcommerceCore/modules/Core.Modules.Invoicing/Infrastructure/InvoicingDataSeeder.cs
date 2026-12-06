using System;
using System.Linq;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Invoicing.Infrastructure;

public static class InvoicingDataSeeder
{
    public static void Purge(IInvoicingContext context)
    {
        var db = (DbContext)context;
        context.FiscalInvoiceItems.RemoveRange(context.FiscalInvoiceItems);
        context.FiscalInvoices.RemoveRange(context.FiscalInvoices);
        context.ShipperReceiverFiscalValidations.RemoveRange(context.ShipperReceiverFiscalValidations);
        context.FiscalAudits.RemoveRange(context.FiscalAudits);
        db.SaveChanges();
    }

    public static void Seed(IInvoicingContext context)
    {
        var db = (DbContext)context;
        if (!context.FiscalInvoices.Any())
        {
            // Seed SP Invoice (Loggi Express)
            var inv1 = FiscalInvoice.Create(
                orderId: Guid.Parse("1024451f-bbb3-42e0-b2f7-6425378b461f"),
                series: 1,
                invoiceNumber: 4120,
                accessKey: "35261100018492000194550010000041201948201945",
                originState: "SP",
                destinationState: "SP",
                customerTaxId: "312.456.789-01",
                customerName: "Gabriel Fontes",
                totalAmount: 2890.00m,
                taxBreakdown: new TaxBreakdown
                {
                    IcmsTotal = 520.20m,
                    PisTotal = 47.69m,
                    CofinsTotal = 219.64m,
                    DifalTotal = 0.00m,
                    EffectiveRate = 0.2725m
                });
            inv1.AddItem(FiscalInvoiceItem.Create(
                inv1.Id,
                Guid.NewGuid(),
                "MacBook Pro M3 Max 36GB Space Black",
                "8471.30.12",
                1,
                2890.00m,
                18.00m,
                1.65m,
                7.60m));
            inv1.Authorize("135260089123456");

            // Seed SP -> RJ Invoice (Total Express)
            var inv2 = FiscalInvoice.Create(
                orderId: Guid.Parse("76fe4653-3268-42c8-b898-95ad24045cc0"),
                series: 1,
                invoiceNumber: 3109,
                accessKey: "35261100018492000194550010000031091839201834",
                originState: "SP",
                destinationState: "RJ",
                customerTaxId: "482.910.384-22",
                customerName: "Mariana Vasconcellos",
                totalAmount: 1850.00m,
                taxBreakdown: new TaxBreakdown
                {
                    IcmsTotal = 222.00m,
                    PisTotal = 30.53m,
                    CofinsTotal = 140.60m,
                    DifalTotal = 148.00m,
                    EffectiveRate = 0.2925m
                });
            inv2.AddItem(FiscalInvoiceItem.Create(
                inv2.Id,
                Guid.NewGuid(),
                "Dell UltraSharp 32 4K USB-C Hub Monitor",
                "8528.52.20",
                1,
                1850.00m,
                12.00m,
                1.65m,
                7.60m));
            inv2.Authorize("135260098456123");

            // Seed SP -> MG Invoice (Sequoia Cargo)
            var inv3 = FiscalInvoice.Create(
                orderId: Guid.Parse("ac2f8bce-3835-439d-aa01-181ea8dbc78a"),
                series: 1,
                invoiceNumber: 2091,
                accessKey: "35261100018492000194550010000020911728394812",
                originState: "SP",
                destinationState: "MG",
                customerTaxId: "931.284.102-55",
                customerName: "Rodrigo Albuquerque",
                totalAmount: 6450.00m,
                taxBreakdown: new TaxBreakdown
                {
                    IcmsTotal = 774.00m,
                    PisTotal = 106.43m,
                    CofinsTotal = 490.20m,
                    DifalTotal = 387.00m,
                    EffectiveRate = 0.2725m
                });
            inv3.AddItem(FiscalInvoiceItem.Create(
                inv3.Id,
                Guid.NewGuid(),
                "Servidor Rack Dell PowerEdge R760 64GB Xeon Silver",
                "8471.49.00",
                1,
                6450.00m,
                12.00m,
                1.65m,
                7.60m));

            context.FiscalInvoices.AddRange(inv1, inv2, inv3);
            db.SaveChanges();
        }
    }
}
