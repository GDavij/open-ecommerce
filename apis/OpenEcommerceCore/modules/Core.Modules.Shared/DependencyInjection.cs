using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Domain.Services;
using Core.Modules.Shared.Messaging.Brokers;
using Core.Modules.Shared.MultiTenancy;
using Core.Modules.Shared.Services;
using Core.Modules.Shared.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Modules.Shared;

public static class DependencyInjection
{
    public static IServiceCollection RegisterSharedModule(this IServiceCollection services)
    {
        // Core configuration & domain services
        services.AddSingleton<IAppConfigService, AppConfigService>();
        services.AddSingleton<IMessageBrokerConfigurator, MessageBrokerConfigurator>();

        // Multi-Tenancy & SaaS Platform services
        services.AddSingleton<ITenantContext, TenantContext>();
        services.AddSingleton<ISaasPlatformService, SaasPlatformService>();

        // Default storage provider fallback (can be decorated or overridden by environment)
        services.AddSingleton<IBlobStorageService, InMemoryBlobStorageService>();

        return services;
    }
}
