using Core.Modules.Ordering.Application.Commands.Cart;
using Core.Modules.Ordering.Application.Commands.Checkout;
using Core.Modules.Ordering.Application.Commands.Orders;
using Core.Modules.Ordering.Infrastructure.Persistence;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.AddCartItem;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.CartOperations;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations;
using Core.Modules.Ordering.Infrastructure.Contexts;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine;
using Wolverine.EntityFrameworkCore;

namespace Core.Modules.Ordering;

public static class DependencyInjection
{
    public static IServiceCollection RegisterOrderingModule(this IServiceCollection services)
    {
        // DbContext
        services.AddDbContext<IOrderingContext, OrderingContext>();

        // Handlers
        services.AddScoped<IAddCartItemCommandHandler, CartHandlers>();
        services.AddScoped<IUpdateCartItemQuantityCommandHandler, CartHandlers>();
        services.AddScoped<IRemoveFromCartCommandHandler, CartHandlers>();
        services.AddScoped<IClearCartCommandHandler, CartHandlers>();
        services.AddScoped<IGetCustomerCartQueryHandler, CartHandlers>();

        services.AddHttpContextAccessor();
        services.AddSingleton<IPaymentAuthorizer, FlaggedPaymentAuthorizer>();
        services.AddScoped<ICheckoutOrderCommandHandler>(sp => new CheckoutOrderCommandHandler(
            sp.GetRequiredService<IOrderingContext>(),
            sp.GetRequiredService<IMessageBus>(),
            sp.GetService<IDbContextOutbox>(),
            sp.GetRequiredService<IPaymentAuthorizer>(),
            sp.GetService<IHttpContextAccessor>()));
        services.AddScoped<IGetCustomerOrdersQueryHandler, OrderQueryAndCommandHandlers>();
        services.AddScoped<IGetOrderByIdQueryHandler, OrderQueryAndCommandHandlers>();
        services.AddScoped<ICancelOrderCommandHandler, OrderQueryAndCommandHandlers>();

        // Validators
        services.AddScoped<AbstractValidator<AddCartItemCommand>, AddCartItemCommandValidator>();
        services.AddScoped<AbstractValidator<UpdateCartItemQuantityCommand>, UpdateCartItemQuantityCommandValidator>();
        services.AddScoped<AbstractValidator<RemoveFromCartCommand>, RemoveFromCartCommandValidator>();
        services.AddScoped<AbstractValidator<ClearCartCommand>, ClearCartCommandValidator>();
        services.AddScoped<AbstractValidator<GetCustomerCartQuery>, GetCustomerCartQueryValidator>();

        services.AddScoped<AbstractValidator<CheckoutOrderCommand>, CheckoutOrderCommandValidator>();
        services.AddScoped<AbstractValidator<GetCustomerOrdersQuery>, GetCustomerOrdersQueryValidator>();
        services.AddScoped<AbstractValidator<GetOrderByIdQuery>, GetOrderByIdQueryValidator>();
        services.AddScoped<AbstractValidator<CancelOrderCommand>, CancelOrderCommandValidator>();

        return services;
    }

    public static IMvcBuilder AddOrderingControllers(this IMvcBuilder mvcBuilder)
    {
        return mvcBuilder.AddApplicationPart(typeof(DependencyInjection).Assembly);
    }

    public static IHost RunOrderingMigrations(this IHost host, bool autoSeed = false)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IOrderingContext>();
        if (context.Database.IsRelational())
        {
            context.Database.EnsureCreated();
        }

        if (autoSeed)
        {
            Infrastructure.OrderingDataSeeder.Seed(context);
        }

        return host;
    }
}
