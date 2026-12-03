using System;
using System.Linq;
using Core.Modules.Shipping.Application.Mqtt;
using Core.Modules.Shipping.Application.Services;
using Core.Modules.Shipping.Application.Validators;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Contracts.Services;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Infrastructure.Contexts;
using Core.Modules.Shipping.Infrastructure.Mqtt;
using Core.Modules.Shipping.Infrastructure.Push;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Modules.Shipping;

public static class DependencyInjection
{
    public static IServiceCollection RegisterShippingModule(this IServiceCollection services)
    {
        var connectionString = Environment.GetEnvironmentVariable("SHIPPING_POSTGRES_DATABASE")
            ?? Environment.GetEnvironmentVariable("STOCK_POSTGRES_DATABASE")
            ?? Environment.GetEnvironmentVariable("USER_ACCESS_POSTGRES_DATABASE")
            ?? "Host=localhost;Port=5432;Database=shipping;Username=postgres;Password=secure_pwd";

        connectionString = connectionString.Replace("dev-postgres-db", "localhost");

        services.AddScoped<IWebPushSender, VapidWebPushSender>();
        services.AddScoped<ShipmentStatusPushInterceptor>();
        services.AddScoped<CourierLocationIngress>();

        services.AddDbContext<ShippingContext>((sp, options) =>
        {
            options.UseNpgsql(connectionString);
            options.AddInterceptors(sp.GetRequiredService<ShipmentStatusPushInterceptor>());
        });

        services.AddScoped<IShippingContext, ShippingContext>();
        services.AddScoped<ITrackingBroadcastService, TrackingBroadcastService>();
        services.AddScoped<IMqttCourierTelemetryService, MqttCourierTelemetryService>();
        services.AddHostedService<CourierLocationSubscriber>();

        services.AddValidatorsFromAssemblyContaining<DispatchShipmentCommandValidator>();

        return services;
    }

    public static IMvcBuilder AddShippingControllers(this IMvcBuilder builder)
    {
        return builder.AddApplicationPart(typeof(DependencyInjection).Assembly);
    }

    public static IHost RunShippingMigrations(this IHost host, bool autoSeed = false)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IShippingContext>();
        var db = ((DbContext)context).Database;
        if (db.IsRelational())
        {
            db.EnsureCreated();
            // EnsureCreated does not add a table to a database that already exists.
            db.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS device_subscriptions (
                    "Id" uuid NOT NULL,
                    "Endpoint" character varying(2048) NOT NULL,
                    "P256dh" character varying(255) NOT NULL,
                    "Auth" character varying(255) NOT NULL,
                    "TrackingNumber" character varying(32) NOT NULL,
                    "CreatedAt" timestamp with time zone NOT NULL,
                    CONSTRAINT "PK_device_subscriptions" PRIMARY KEY ("Id")
                );
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_device_subscriptions_TrackingNumber_Endpoint"
                    ON device_subscriptions ("TrackingNumber", "Endpoint");
                """);
        }

        if (autoSeed)
        {
            Infrastructure.ShippingDataSeeder.Seed(context);
        }

        return host;
    }
}
