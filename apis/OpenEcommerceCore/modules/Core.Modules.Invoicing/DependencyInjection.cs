using System;
using System.Linq;
using Core.Modules.Invoicing.Application.Services;
using Core.Modules.Invoicing.Application.Validators;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Enums;
using Core.Modules.Invoicing.Domain.Strategies;
using Core.Modules.Invoicing.Infrastructure.Contexts;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Modules.Invoicing;

public static class DependencyInjection
{
    public static IServiceCollection RegisterInvoicingModule(this IServiceCollection services)
    {
        var connectionString = Environment.GetEnvironmentVariable("INVOICING_POSTGRES_DATABASE")
            ?? Environment.GetEnvironmentVariable("STOCK_POSTGRES_DATABASE")
            ?? "Host=localhost;Port=5432;Database=openecommerce_invoicing;Username=core-dev;Password=secure_database_password";

        services.AddDbContext<InvoicingContext>(options =>
        {
            options.UseNpgsql(connectionString.Replace("dev-postgres-db", "localhost"));
        });

        services.AddScoped<IInvoicingContext, InvoicingContext>();

        // Tax Strategies
        services.AddSingleton<IBrazilianStateTaxStrategy, SaoPauloStateTaxStrategy>();
        services.AddSingleton<IBrazilianStateTaxStrategy, RioDeJaneiroStateTaxStrategy>();
        services.AddSingleton<IBrazilianStateTaxStrategy, MinasGeraisStateTaxStrategy>();
        services.AddSingleton<IBrazilianStateTaxStrategy, ParanaStateTaxStrategy>();
        services.AddSingleton<IBrazilianStateTaxStrategy, RioGrandeDoSulStateTaxStrategy>();
        services.AddSingleton<IBrazilianStateTaxStrategy, DefaultBrazilianStateTaxStrategy>();

        // Invoicing & Fiscal Services
        services.AddHttpContextAccessor();
        services.AddScoped<IBrazilianTaxCalculationService, BrazilianTaxCalculationService>();
        services.AddSingleton<INfeAccessKeyGenerator, NfeAccessKeyGenerator>();
        services.AddScoped<ISefazIntegrationService, LocalSefazIntegrationService>();
        services.AddScoped<INfseIntegrationService, LocalNfseIntegrationService>();
        services.AddScoped<Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract.IAwsTextractClientAdapter, Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract.AwsTextractClientAdapter>();
        services.AddScoped<Core.Modules.Invoicing.Infrastructure.Ocr.LocalVision.IQwenVisionClientAdapter, Core.Modules.Invoicing.Infrastructure.Ocr.LocalVision.QwenVisionClientAdapter>();
        services.AddScoped<Core.Modules.Invoicing.Infrastructure.Ocr.LocalTesseract.ILocalTesseractAdapter, Core.Modules.Invoicing.Infrastructure.Ocr.LocalTesseract.LocalTesseractAdapter>();
        services.AddScoped<IFiscalOcrIntegrationService, FiscalOcrIntegrationService>();
        services.AddScoped<IFiscalDocumentIntelligenceService, FiscalOcrIntegrationService>();
        services.AddScoped<IFiscalDomainService, FiscalDomainService>();
        services.AddScoped<IMlFiscalValidationService, MlFiscalValidationService>();
        services.AddHostedService<AnnualTaxRateSyncWorker>();

        services.AddValidatorsFromAssemblyContaining<IssueFiscalInvoiceCommandValidator>();

        return services;
    }

    public static IMvcBuilder AddInvoicingControllers(this IMvcBuilder builder)
    {
        return builder.AddApplicationPart(typeof(DependencyInjection).Assembly);
    }

    public static IHost RunInvoicingMigrations(this IHost host, bool autoSeed = false)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IInvoicingContext>();
        var db = ((DbContext)context).Database;
        if (db.IsRelational())
        {
            db.EnsureCreated();
        }

        if (autoSeed)
        {
            Infrastructure.InvoicingDataSeeder.Seed(context);
        }

        return host;
    }
}
