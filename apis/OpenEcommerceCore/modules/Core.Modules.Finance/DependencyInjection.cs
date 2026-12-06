using Core.Modules.Finance.Application;
using Core.Modules.Finance.Infrastructure.Persistence;
using Core.Modules.Finance.Domain.Contracts.Http;
using Core.Modules.Finance.Infrastructure.Contexts;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Modules.Finance;

public static class DependencyInjection
{
    public static IServiceCollection RegisterFinanceModule(this IServiceCollection services)
    {
        // DbContext
        services.AddDbContext<IFinanceContext, FinanceContext>();

        // Handlers
        services.AddScoped<IApproveRestockOrderCommandHandler, FinanceAuthorizationsHandlers>();
        services.AddScoped<IDenyRestockOrderCommandHandler, FinanceAuthorizationsHandlers>();
        services.AddScoped<IRegisterVendorInvoiceCommandHandler, FinanceInvoicesHandlers>();
        services.AddScoped<IPayVendorInvoiceCommandHandler, FinanceInvoicesHandlers>();
        services.AddScoped<IListInvoicesQueryHandler, FinanceInvoicesHandlers>();
        services.AddScoped<IGetBudgetQueryHandler, FinanceBudgetHandlers>();
        services.AddScoped<TreasuryHandlers>();

        // Validators
        services.AddScoped<AbstractValidator<ApproveRestockOrderCommand>, ApproveRestockOrderCommandValidator>();
        services.AddScoped<AbstractValidator<DenyRestockOrderCommand>, DenyRestockOrderCommandValidator>();
        services.AddScoped<AbstractValidator<RegisterVendorInvoiceCommand>, RegisterVendorInvoiceCommandValidator>();
        services.AddScoped<AbstractValidator<PayVendorInvoiceCommand>, PayVendorInvoiceCommandValidator>();
        services.AddScoped<AbstractValidator<GetBudgetQuery>, GetBudgetQueryValidator>();

        return services;
    }

    public static IMvcBuilder AddFinanceControllers(this IMvcBuilder mvcBuilder)
    {
        return mvcBuilder.AddApplicationPart(typeof(DependencyInjection).Assembly);
    }

    public static IHost RunFinanceMigrations(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IFinanceContext>();
        if (context.Database.IsRelational())
        {
            context.Database.EnsureCreated();
            context.Database.ExecuteSqlRaw(
                """
                CREATE TABLE IF NOT EXISTS "TaxSettlementGuides" (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "GuideCode" character varying(40) NOT NULL,
                    "TaxType" character varying(40) NOT NULL,
                    "Description" character varying(300) NOT NULL,
                    "CompetenceMonth" character varying(7) NOT NULL,
                    "DueDate" timestamp with time zone NOT NULL,
                    "Amount" numeric(18,2) NOT NULL,
                    "Status" character varying(20) NOT NULL,
                    "AuthProtocol" character varying(80) NULL,
                    "CreatedAt" timestamp with time zone NOT NULL
                );
                """);
        }
        return host;
    }
}
