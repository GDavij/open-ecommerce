using System;
using System.Linq;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Shipping.Infrastructure;

public static class ShippingDataSeeder
{
    public static void Purge(IShippingContext context)
    {
        var db = (DbContext)context;
        context.DeliveryManifestStops.RemoveRange(context.DeliveryManifestStops);
        context.DeliveryManifests.RemoveRange(context.DeliveryManifests);
        context.DeviceSubscriptions.RemoveRange(context.DeviceSubscriptions);
        context.Waypoints.RemoveRange(context.Waypoints);
        context.Shipments.RemoveRange(context.Shipments);
        context.LogisticsHubs.RemoveRange(context.LogisticsHubs);
        db.SaveChanges();
    }

    public static void Seed(IShippingContext context)
    {
        var db = (DbContext)context;

        // 1. Logistics Hubs
        if (!context.LogisticsHubs.Any())
        {
            context.LogisticsHubs.AddRange(
                LogisticsHub.Create(
                    "CD-01-SP",
                    "Centro de Distribuição Mega-Hub Mooca/Brás",
                    "DistributionCenter",
                    "Av. do Estado",
                    "4500",
                    "Mooca",
                    "São Paulo",
                    "SP",
                    "03105-000",
                    -23.5489,
                    -46.6125,
                    50000,
                    34200,
                    24,
                    18,
                    42,
                    1450,
                    35.0),
                LogisticsHub.Create(
                    "CD-02-CPS",
                    "CD Regional Intermodal Campinas",
                    "DistributionCenter",
                    "Rodovia Anhanguera, km 98",
                    "S/N",
                    "Distrito Industrial",
                    "Campinas",
                    "SP",
                    "13064-000",
                    -22.9099,
                    -47.0626,
                    38000,
                    26400,
                    18,
                    14,
                    28,
                    980,
                    60.0),
                LogisticsHub.Create(
                    "CD-03-GRU",
                    "Terminal Aéreo & Carga Expressa Guarulhos",
                    "AirCargoHub",
                    "Rodovia Hélio Smidt",
                    "1000",
                    "Aeroporto",
                    "Guarulhos",
                    "SP",
                    "07190-100",
                    -23.4356,
                    -46.4731,
                    25000,
                    18900,
                    16,
                    12,
                    22,
                    1820,
                    45.0),
                LogisticsHub.Create(
                    "XD-01-SBC",
                    "Cross-Docking ABC Paulista (Anchieta)",
                    "CrossDocking",
                    "Av. Piraporinha",
                    "1200",
                    "Vila Planalto",
                    "São Bernardo do Campo",
                    "SP",
                    "09891-000",
                    -23.6944,
                    -46.5654,
                    15000,
                    7200,
                    14,
                    11,
                    16,
                    860,
                    25.0),
                LogisticsHub.Create(
                    "XD-02-OSA",
                    "Centro Operacional Oeste (Castello Branco / Osasco)",
                    "CrossDocking",
                    "Av. Getúlio Vargas",
                    "800",
                    "Jardim Piratininga",
                    "Osasco",
                    "SP",
                    "06233-110",
                    -23.5329,
                    -46.7920,
                    20000,
                    12400,
                    16,
                    12,
                    20,
                    920,
                    30.0)
            );
            db.SaveChanges();
        }

        // 2. Shipments
        if (!context.Shipments.Any())
        {
            var s1 = Shipment.Create(
                Guid.Parse("1024451f-bbb3-42e0-b2f7-6425378b461f"),
                "Loggi Express Direct",
                new RecipientAddress
                {
                    Street = "Av. Paulista",
                    Number = "1578",
                    Neighborhood = "Bela Vista",
                    City = "São Paulo",
                    State = "SP",
                    PostalCode = "01310-200"
                },
                customTrackingNumber: "OE-BR-994120-SP",
                estimatedDelivery: DateTime.UtcNow.AddMinutes(45),
                customVerificationCode: "849201");

            s1.ApproveFiscalIntake("35261100018492000194550010000041201948201945");
            s1.Dispatch(Guid.Parse("9649ff45-aa81-47af-9531-e4fce1807ba5"), DateTime.UtcNow.AddMinutes(45));
            s1.MarkOutForDelivery();
            s1.AddWaypoint(-23.5489, -46.6125, 0.0, 180.0);
            s1.AddWaypoint(-23.5580, -46.6260, 38.5, 215.0);
            s1.AddWaypoint(-23.5650, -46.6380, 44.0, 240.0);
            s1.AddWaypoint(-23.5614, -46.6560, 22.0, 260.0);

            var s2 = Shipment.Create(
                Guid.Parse("76fe4653-3268-42c8-b898-95ad24045cc0"),
                "Total Express SP Priority",
                new RecipientAddress
                {
                    Street = "Av. Brigadeiro Faria Lima",
                    Number = "3477",
                    Neighborhood = "Itaim Bibi",
                    City = "São Paulo",
                    State = "SP",
                    PostalCode = "04538-133"
                },
                customTrackingNumber: "OE-BR-883109-SP",
                estimatedDelivery: DateTime.UtcNow.AddHours(2),
                customVerificationCode: "312745");

            s2.ApproveFiscalIntake("35261100018492000194550010000031091839201834");
            s2.Dispatch(Guid.Parse("bb0e39b8-7c85-4a9d-bf2c-cdf48e71662c"), DateTime.UtcNow.AddHours(2));
            s2.MarkInTransit();
            s2.AddWaypoint(-22.9099, -47.0626, 0.0, 150.0);
            s2.AddWaypoint(-23.4750, -46.7820, 85.0, 160.0);
            s2.AddWaypoint(-23.5180, -46.7010, 62.0, 175.0);
            s2.AddWaypoint(-23.5860, -46.6820, 35.0, 195.0);

            var s3 = Shipment.Create(
                Guid.Parse("ac2f8bce-3835-439d-aa01-181ea8dbc78a"),
                "Sequoia Cargo Intermodal",
                new RecipientAddress
                {
                    Street = "Av. Engenheiro Luís Carlos Berrini",
                    Number = "105",
                    Neighborhood = "Cidade Monções",
                    City = "São Paulo",
                    State = "SP",
                    PostalCode = "04571-010"
                },
                customTrackingNumber: "OE-BR-772091-SP",
                estimatedDelivery: DateTime.UtcNow.AddHours(4),
                customVerificationCode: "591034");

            s3.Dispatch(Guid.Parse("a51dd9db-4597-4ad3-a750-a0d1bfcd3ff5"), DateTime.UtcNow.AddHours(4));
            s3.AddWaypoint(-23.5489, -46.6125, 0.0, 0.0);

            context.Shipments.AddRange(s1, s2, s3);
            db.SaveChanges();
        }

        // 3. Delivery Manifests
        if (!context.DeliveryManifests.Any())
        {
            var shipments = context.Shipments.ToList();
            var loggi = shipments.FirstOrDefault(s => s.TrackingNumber.Contains("994120"));
            var totalExp = shipments.FirstOrDefault(s => s.TrackingNumber.Contains("883109"));
            var sequoia = shipments.FirstOrDefault(s => s.TrackingNumber.Contains("772091"));

            if (loggi != null)
            {
                var m1 = DeliveryManifest.Create(
                    courierId: loggi.CourierId ?? Guid.Parse("9649ff45-aa81-47af-9531-e4fce1807ba5"),
                    customManifestNumber: "MNF-2026-0081",
                    notes: "Circuito Metropolitano SP - Paulista / Centro Expandido");
                m1.AddStop(loggi.Id, 1);
                m1.Dispatch();
                context.DeliveryManifests.Add(m1);
            }

            if (totalExp != null)
            {
                var m2 = DeliveryManifest.Create(
                    courierId: totalExp.CourierId ?? Guid.Parse("bb0e39b8-7c85-4a9d-bf2c-cdf48e71662c"),
                    customManifestNumber: "MNF-2026-0082",
                    notes: "Corredor Faria Lima & Pinheiros Expresso");
                m2.AddStop(totalExp.Id, 1);
                m2.Dispatch();
                context.DeliveryManifests.Add(m2);
            }

            if (sequoia != null)
            {
                var m3 = DeliveryManifest.Create(
                    courierId: sequoia.CourierId ?? Guid.Parse("a51dd9db-4597-4ad3-a750-a0d1bfcd3ff5"),
                    customManifestNumber: "MNF-2026-0083",
                    notes: "Intermodal Berrini WTC Carga Pesada");
                m3.AddStop(sequoia.Id, 1);
                context.DeliveryManifests.Add(m3);
            }

            db.SaveChanges();
        }
    }
}
