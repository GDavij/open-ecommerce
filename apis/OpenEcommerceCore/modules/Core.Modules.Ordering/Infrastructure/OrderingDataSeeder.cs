using System;
using System.Linq;
using Core.Modules.Ordering.Infrastructure.Persistence;
using Core.Modules.Ordering.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Modules.Ordering.Infrastructure;

public static class OrderingDataSeeder
{
    public static void Purge(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IOrderingContext>();
        Purge(context);
    }

    public static void Seed(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IOrderingContext>();
        Seed(context);
    }

    public static int GetOrderCount(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IOrderingContext>();
        return context.Orders.Count();
    }

    internal static void Purge(IOrderingContext context)
    {
        var db = (DbContext)context;
        context.OrderItems.RemoveRange(context.OrderItems);
        context.Orders.RemoveRange(context.Orders);
        context.ShoppingCartItems.RemoveRange(context.ShoppingCartItems);
        context.ShoppingCarts.RemoveRange(context.ShoppingCarts);
        db.SaveChanges();
    }

    internal static void Seed(IOrderingContext context)
    {
        var db = (DbContext)context;
        if (!context.Orders.Any())
        {
            var o1 = Order.Create(
                customerId: Guid.Parse("31245678-0000-0000-0000-000000000001"),
                shippingStreet: "Av. Paulista, 1578",
                shippingNeighbourhood: "Bela Vista",
                shippingState: "SP",
                shippingZipCode: 01310200);
            o1.AddItem(Guid.NewGuid(), "MacBook Pro M3 Max 36GB Space Black", 2890.00m, 1);
            o1.MarkPaid(DateTime.UtcNow.AddHours(-3));

            var o2 = Order.Create(
                customerId: Guid.Parse("48291038-0000-0000-0000-000000000002"),
                shippingStreet: "Av. Brigadeiro Faria Lima, 3477",
                shippingNeighbourhood: "Itaim Bibi",
                shippingState: "SP",
                shippingZipCode: 04538133);
            o2.AddItem(Guid.NewGuid(), "Dell UltraSharp 32 4K USB-C Hub Monitor", 1850.00m, 1);
            o2.MarkPaid(DateTime.UtcNow.AddHours(-5));

            var o3 = Order.Create(
                customerId: Guid.Parse("93128410-0000-0000-0000-000000000003"),
                shippingStreet: "Av. Engenheiro Luís Carlos Berrini, 105",
                shippingNeighbourhood: "Cidade Monções",
                shippingState: "SP",
                shippingZipCode: 04571010);
            o3.AddItem(Guid.NewGuid(), "Servidor Rack Dell PowerEdge R760 64GB Xeon Silver", 6450.00m, 1);
            o3.MarkPaid(DateTime.UtcNow.AddHours(-1));

            var o4 = Order.Create(
                customerId: Guid.Parse("31245678-0000-0000-0000-000000000001"),
                shippingStreet: "Rua Oscar Freire, 920",
                shippingNeighbourhood: "Cerqueira César",
                shippingState: "SP",
                shippingZipCode: 01426001);
            o4.AddItem(Guid.NewGuid(), "Zebra DS2208 Handheld Barcode Scanner", 450.00m, 2);

            context.Orders.AddRange(o1, o2, o3, o4);
            db.SaveChanges();
        }
    }
}
