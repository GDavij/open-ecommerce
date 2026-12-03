using System.Reflection;
using Core.Modules.Audit.Application.Http.Queries.AuditLogs;
using Core.Modules.Audit.Infrastructure.Persistence;
using Core.Modules.Audit.Domain.Contracts.Http.Queries.AuditLogs;
using Core.Modules.Audit.Infrastructure.Contexts;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Modules.Audit;

public static class DependencyInjection
{
    public static IServiceCollection RegisterAuditModule(this IServiceCollection services)
    {
        services.AddDbContext<IAuditContext, AuditContext>();

        services.AddScoped<AbstractValidator<SearchAuditLogsQuery>, SearchAuditLogsQueryValidator>();
        services.AddScoped<ISearchAuditLogsQueryHandler, SearchAuditLogsQueryHandler>();

        return services;
    }

    public static IMvcBuilder AddAuditControllers(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.AddApplicationPart(Assembly.GetExecutingAssembly());
        return mvcBuilder;
    }

    public static WebApplication RunAuditMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IAuditContext>();
        // This module has no EF migration history yet. Ensure its additive ledger schema
        // even when broker tables already exist in the dedicated database.
        context.Database.EnsureCreated();
        context.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS "AuditLogs" (
                "Id" uuid PRIMARY KEY,
                "TimestampUtc" timestamp with time zone NOT NULL,
                "ModuleName" varchar(100) NOT NULL,
                "Action" varchar(150) NOT NULL,
                "ActorId" uuid NULL,
                "ActorType" varchar(50) NOT NULL,
                "IpAddress" varchar(45) NULL,
                "DetailsJson" text NOT NULL,
                "CorrelationId" uuid NULL
            );
            CREATE INDEX IF NOT EXISTS "IX_AuditLogs_TimestampUtc" ON "AuditLogs" ("TimestampUtc");
            CREATE INDEX IF NOT EXISTS "IX_AuditLogs_ModuleName" ON "AuditLogs" ("ModuleName");
            CREATE INDEX IF NOT EXISTS "IX_AuditLogs_Action" ON "AuditLogs" ("Action");
            CREATE INDEX IF NOT EXISTS "IX_AuditLogs_ActorId" ON "AuditLogs" ("ActorId");
            """);

        return app;
    }
}
