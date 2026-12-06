using Core.Modules.Customers.Application.Commands.AddCustomerAddress;
using Core.Modules.Customers.Application.Commands.LogCustomerInteraction;
using Core.Modules.Customers.Application.Commands.UpdateCustomerProfile;
using Core.Modules.Customers.Application.Queries.GetCustomerById;
using Core.Modules.Customers.Application.Queries.GetCustomerProfile;
using Core.Modules.Customers.Application.Queries.ListCustomerAddresses;
using Core.Modules.Customers.Application.Queries.SearchCustomers;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.AddCustomerAddress;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.LogCustomerInteraction;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.UpdateCustomerProfile;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.GetCustomerById;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.GetCustomerProfile;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.ListCustomerAddresses;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.SearchCustomers;
using Core.Modules.Customers.Infrastructure.Contexts;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Modules.Customers;

public static class DependencyInjection
{
    public static IServiceCollection RegisterCustomersModule(this IServiceCollection services)
    {
        // DbContext
        services.AddDbContext<ICustomersContext, CustomersContext>();

        // Handlers
        services.AddScoped<IUpdateCustomerProfileCommandHandler, UpdateCustomerProfileCommandHandler>();
        services.AddScoped<IAddCustomerAddressCommandHandler, AddCustomerAddressCommandHandler>();
        services.AddScoped<ILogCustomerInteractionCommandHandler, LogCustomerInteractionCommandHandler>();
        services.AddScoped<IGetCustomerProfileQueryHandler, GetCustomerProfileQueryHandler>();
        services.AddScoped<IListCustomerAddressesQueryHandler, ListCustomerAddressesQueryHandler>();
        services.AddScoped<ISearchCustomersQueryHandler, SearchCustomersQueryHandler>();
        services.AddScoped<IGetCustomerByIdQueryHandler, GetCustomerByIdQueryHandler>();

        // Validators
        services.AddScoped<AbstractValidator<UpdateCustomerProfileCommand>, UpdateCustomerProfileCommandValidator>();
        services.AddScoped<AbstractValidator<AddCustomerAddressCommand>, AddCustomerAddressCommandValidator>();
        services.AddScoped<AbstractValidator<LogCustomerInteractionCommand>, LogCustomerInteractionCommandValidator>();
        services.AddScoped<AbstractValidator<GetCustomerProfileQuery>, GetCustomerProfileQueryValidator>();
        services.AddScoped<AbstractValidator<ListCustomerAddressesQuery>, ListCustomerAddressesQueryValidator>();
        services.AddScoped<AbstractValidator<SearchCustomersQuery>, SearchCustomersQueryValidator>();
        services.AddScoped<AbstractValidator<GetCustomerByIdQuery>, GetCustomerByIdQueryValidator>();

        return services;
    }

    public static IMvcBuilder AddCustomersControllers(this IMvcBuilder mvcBuilder)
    {
        return mvcBuilder.AddApplicationPart(typeof(DependencyInjection).Assembly);
    }

    public static IHost RunCustomersMigrations(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ICustomersContext>();
        if (context.Database.IsRelational())
            context.Database.Migrate();
        return host;
    }
}
