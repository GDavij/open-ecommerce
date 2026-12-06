using System;
using System.Collections.Generic;
using System.Linq;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Domain.Entities;
using Core.Modules.Stock.Domain.Entities.Product;
using Core.Modules.Stock.Domain.Entities.RestockOrder;
using Core.Modules.Stock.Infrastructure.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Modules.Stock.Infrastructure;

public record StockProductDto(
    Guid Id,
    string Name,
    string? Description,
    string? SKU,
    string EAN,
    decimal Price,
    int StockUnitCount,
    int ReservedUnitCount,
    int AvailableStock,
    string Brand,
    string? Supplier);

public record RestockOrderDto(
    Guid Id,
    string Status,
    decimal TotalExpectedCost,
    DateTime CreatedAt,
    int ItemsCount);

public record CatalogSummaryDto(
    List<StockProductDto> Products,
    List<RestockOrderDto> RestockOrders,
    int TotalInventoryUnits,
    int TotalReservedUnits,
    int TotalAvailableUnits,
    decimal TotalCatalogValueBrl);

public static class StockDataSeeder
{
    public static CatalogSummaryDto GetCatalogSummary(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IStockContext>();
        var db = (DbContext)context;
        db.Database.EnsureCreated();

        var products = context.Products
            .Include(p => p.Brand)
            .Include(p => p.Suppliers)
            .ToList()
            .Select(p => new StockProductDto(
                p.Id,
                p.Name,
                p.Description,
                p.SKU,
                p.EAN,
                p.Price,
                p.StockUnitCount,
                p.ReservedUnitCount,
                p.AvailableStockUnitCount,
                p.Brand != null ? p.Brand.Name : "OpenEcommerce",
                p.Suppliers.FirstOrDefault()?.Name
            ))
            .ToList();

        var restocks = context.RestockOrders
            .Include(r => r.Items)
            .OrderByDescending(r => r.CreatedAt)
            .Take(10)
            .ToList()
            .Select(r => new RestockOrderDto(
                r.Id,
                r.Status.ToString(),
                r.TotalExpectedCost,
                r.CreatedAt,
                r.Items.Count
            ))
            .ToList();

        return new CatalogSummaryDto(
            products,
            restocks,
            products.Sum(p => p.StockUnitCount),
            products.Sum(p => p.ReservedUnitCount),
            products.Sum(p => p.AvailableStock),
            products.Sum(p => p.StockUnitCount * p.Price)
        );
    }

    public static bool AdjustStock(IServiceProvider serviceProvider, Guid productId, int delta)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IStockContext>();
        var db = (DbContext)context;
        db.Database.EnsureCreated();

        var product = context.Products.FirstOrDefault(p => p.Id == productId);
        if (product == null) return false;

        if (delta > 0)
        {
            product.IncrementStock(delta);
        }
        else if (delta < 0)
        {
            product.DecrementStock(-delta, new StockDateTimeProvider());
        }

        db.SaveChanges();
        return true;
    }

    public static void Purge(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IStockContext>();
        Purge(context);
    }

    public static void Seed(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IStockContext>();
        var timeProvider = scope.ServiceProvider.GetService<IStockDateTimeProvider>() ?? new StockDateTimeProvider();
        Seed(context, timeProvider);
    }

    public static int GetStockCount(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IStockContext>();
        var db = (DbContext)context;
        try
        {
            db.Database.EnsureCreated();
            return context.Products.Count();
        }
        catch
        {
            return 0;
        }
    }

    internal static void Purge(IStockContext context)
    {
        var db = (DbContext)context;
        db.Database.EnsureCreated();
        context.RestockOrderMessages.RemoveRange(context.RestockOrderMessages);
        context.RestockOrderItems.RemoveRange(context.RestockOrderItems);
        context.RestockOrders.RemoveRange(context.RestockOrders);
        context.Products.RemoveRange(context.Products);
        context.Suppliers.RemoveRange(context.Suppliers);
        context.Brands.RemoveRange(context.Brands);
        context.Addresses.RemoveRange(context.Addresses);
        db.SaveChanges();
    }

    internal static void Seed(IStockContext context, IStockDateTimeProvider dateTimeProvider)
    {
        var db = (DbContext)context;
        db.Database.EnsureCreated();
        if (context.Products.Any()) return;

        // 1. Brands
        var bApple = Brand.Create("Apple Inc.", "Enterprise workstations, MacBooks, and mobile engineering hardware");
        var bZebra = Brand.Create("Zebra Technologies", "Rugged logistics terminals, RFID readers, and industrial scanners");
        var bCisco = Brand.Create("Cisco Systems", "High-throughput modular switches, routers, and edge transceivers");
        var bSchneider = Brand.Create("Schneider Electric", "Three-phase modular UPS systems and data center power distribution");
        var bHoneywell = Brand.Create("Honeywell Safety", "Area-imaging 2D cordless scanners and industrial mobile computers");

        context.Brands.AddRange(bApple, bZebra, bCisco, bSchneider, bHoneywell);
        db.SaveChanges();

        // 2. Suppliers
        var addrZebra = Address.Create("SP", 06460040, "Tamboré", "Av. Marcos Penteado de Ulhôa Rodrigues, 939");
        var addrCisco = Address.Create("SP", 04543907, "Itaim Bibi", "Av. Pres. Juscelino Kubitschek, 1909");
        var addrSchneider = Address.Create("SP", 04719002, "Chácara Santo Antônio", "Av. das Nações Unidas, 18605");

        context.Addresses.AddRange(addrZebra, addrCisco, addrSchneider);
        db.SaveChanges();

        var supZebra = Supplier.Create(
            Guid.Parse("11111111-2222-3333-4444-555555555501"),
            "Zebra Latin America Distribution",
            "logistics.latam@zebra.com",
            "11 3894-2000",
            addrZebra,
            142);

        var supCisco = Supplier.Create(
            Guid.Parse("11111111-2222-3333-4444-555555555502"),
            "Cisco Systems do Brasil Ltda",
            "enterprise.br@cisco.com",
            "11 5508-6000",
            addrCisco,
            98);

        var supSchneider = Supplier.Create(
            Guid.Parse("11111111-2222-3333-4444-555555555503"),
            "Schneider Electric Brasil",
            "datacenter.solutions@se.com",
            "11 3466-4000",
            addrSchneider,
            64);

        context.Suppliers.AddRange(supZebra, supCisco, supSchneider);
        db.SaveChanges();

        // 3. Products
        var p1 = Product.Create(
            bApple,
            "MacBook Pro M3 Max 36GB Space Black",
            "16-inch Liquid Retina XDR, Apple M3 Max 14-core CPU, 30-core GPU, 36GB Unified Memory, 1TB SSD",
            "MBP-M3-36G-BLK",
            "7891000000018",
            "195949000101",
            22890.00m,
            42,
            dateTimeProvider);
        p1.ReserveStock(2, dateTimeProvider);

        var p2 = Product.Create(
            bZebra,
            "Zebra TC52x Rugged Android Scanner",
            "Enterprise touch mobile computer, SE4720 2D imager, Android 11 GMS, 4GB RAM, IP68 sealed",
            "ZBR-TC52X-2D",
            "7891000000025",
            "880020000202",
            4200.00m,
            150,
            dateTimeProvider);
        p2.ReserveStock(8, dateTimeProvider);

        var p3 = Product.Create(
            bCisco,
            "Cisco Catalyst 9300 48-Port PoE Switch",
            "Layer 3 stackable enterprise switch, 48x 1G PoE+ ports, 437W PoE budget, dual modular uplink slots",
            "CSC-CAT9300-48P",
            "7891000000032",
            "020030000303",
            16800.00m,
            28,
            dateTimeProvider);
        p3.ReserveStock(4, dateTimeProvider);

        var p4 = Product.Create(
            bSchneider,
            "Schneider Galaxy VS 40kW Modular UPS",
            "High-efficiency 3-phase modular UPS system, ECOnversion 99% mode, internal smart VRLA batteries",
            "SCH-GVS-40KW",
            "7891000000049",
            "030040000404",
            89000.00m,
            6,
            dateTimeProvider);
        p4.ReserveStock(1, dateTimeProvider);

        var p5 = Product.Create(
            bHoneywell,
            "Honeywell Xenon Ultra 1960g Cordless Imager",
            "Bluetooth area-imaging scanner with disinfectant-ready housing, disinfectant-ready medical / logistics casing",
            "HNW-XENON-1960G",
            "7891000000056",
            "040050000505",
            2450.00m,
            95,
            dateTimeProvider);

        context.Products.AddRange(p1, p2, p3, p4, p5);
        db.SaveChanges();

        // 4. Restock Orders
        var roItemsZebra = new List<RestockOrderItem>
        {
            RestockOrderItem.Create(p2.Id, 25, 3100.00m)
        };
        var ro1 = RestockOrder.Create(supZebra.Id, roItemsZebra, 77500.00m, dateTimeProvider.UtcNow.AddDays(-2));
        ro1.Approve(dateTimeProvider.UtcNow.AddDays(-1));

        var roItemsCisco = new List<RestockOrderItem>
        {
            RestockOrderItem.Create(p3.Id, 10, 11800.00m)
        };
        var ro2 = RestockOrder.Create(supCisco.Id, roItemsCisco, 118000.00m, dateTimeProvider.UtcNow.AddHours(-18));
        ro2.Approve(dateTimeProvider.UtcNow.AddHours(-12));

        context.RestockOrders.AddRange(ro1, ro2);
        db.SaveChanges();
    }
}
