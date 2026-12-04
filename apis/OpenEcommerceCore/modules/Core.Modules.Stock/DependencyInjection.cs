using System.Reflection;
using Azure.Identity;
using Wolverine;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Stock.API.Controllers;
using Core.Modules.Stock.Application.Http.Commands;
using Core.Modules.Stock.Application.Http.Commands.AddImageToProduct;
using Core.Modules.Stock.Application.Http.Commands.CreateBrand;
using Core.Modules.Stock.Application.Http.Commands.CreateMeasureUnit;
using Core.Modules.Stock.Application.Http.Commands.CreateProduct;
using Core.Modules.Stock.Application.Http.Commands.CreateProductTag;
using Core.Modules.Stock.Application.Http.Commands.DeleteBrand;
using Core.Modules.Stock.Application.Http.Commands.DeleteMeasureUnit;
using Core.Modules.Stock.Application.Http.Commands.DeleteProduct;
using Core.Modules.Stock.Application.Http.Commands.DeleteProductTag;
using Core.Modules.Stock.Application.Http.Commands.RemoveImageFromProduct;
using Core.Modules.Stock.Application.Http.Commands.UpdateBrand;
using Core.Modules.Stock.Application.Http.Commands.UpdateMeasureUnit;
using Core.Modules.Stock.Application.Http.Commands.UpdateProduct;
using Core.Modules.Stock.Application.Http.Commands.UpdateProductTag;
using Core.Modules.Stock.Application.Http.Queries.GetBrand;
using Core.Modules.Stock.Application.Http.Queries.GetMeasureUnit;
using Core.Modules.Stock.Application.Http.Queries.GetProduct;
using Core.Modules.Stock.Application.Http.Queries.GetProductTag;
using Core.Modules.Stock.Application.Http.Queries.ListMeasureUnits;
using Core.Modules.Stock.Application.Http.Queries.ListProductTags;
using Core.Modules.Stock.Application.Http.Queries.SearchBrand;
using Core.Modules.Stock.Application.Http.Queries.SearchProduct;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.AddImageToProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateMeasureUnit;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateProductTag;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteMeasureUnit;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteProductTag;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.RemoveImageFromProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateMeasureUnit;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateProductTag;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetMeasureUnit;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetProduct;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetProductTag;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.ListMeasureUnits;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.ListProductTags;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchBrand;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchProduct;
using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Infrastructure.Contexts;
using Core.Modules.Stock.Infrastructure.Providers;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Modules.Stock;

public static class DependencyInjection
{
    public static IServiceCollection RegisterStockModule(this IServiceCollection services)
    {
        // Handlers
        services.AddScoped<IAddImageToProductCommandHandler, AddImageToProductCommandHandler>();
        services.AddScoped<IRemoveImageFromProductCommandHandler, RemoveImageFromProductCommandHandler>();
        services.AddScoped<ICreateBrandCommandHandler, CreateBrandCommandHandler>();
        services.AddScoped<IDeleteBrandCommandHandler, DeleteBrandCommandHandler>();
        services.AddScoped<IUpdateBrandCommandHandler, UpdateBrandCommandHandler>();
        services.AddScoped<IGetBrandQueryHandler, GetBrandQueryHandler>();
        services.AddScoped<ISearchBrandQueryHandler, SearchBrandQueryHandler>();
        services.AddScoped<ICreateMeasureUnitCommandHandler, CreateMeasureUnitCommandHandler>();
        services.AddScoped<IDeleteMeasureUnitUseCase, DeleteMeasureUnitCommandHandler>();
        services.AddScoped<IUpdateMeasureUnitCommandHandler, UpdateMeasureUnitCommandHandler>();
        services.AddScoped<IGetMeasureUnitQueryHandler, GetMeasureUnitQueryHandler>();
        services.AddScoped<IListMeasureUnitsQueryHandler, ListMeasureUnitsQueryHandler>();
        services.AddScoped<ICreateProductCommandHandler, CreateProductCommandHandler>();
        services.AddScoped<IDeleteProductCommandHandler, DeleteProductCommandHandler>();
        services.AddScoped<IUpdateProductCommandHandler, UpdateProductCommandHandler>();
        services.AddScoped<IGetProductQueryHandler, GetProductQueryHandler>();
        services.AddScoped<ISearchProductQueryHandler, SearchProductQueryHandler>();
        services.AddScoped<ICreateProductTagCommandHandler, CreateProductTagCommandHandler>();
        services.AddScoped<IUpdateProductTagCommandHandler, UpdateProductTagCommandHandler>();
        services.AddScoped<IDeleteProductTagCommandHandler, DeleteProductTagCommandHandler>();
        services.AddScoped<IGetProductTagQueryHandler, GetProductTagQueryHandler>();
        services.AddScoped<IListProductTagsQueryHandler, ListProductTagsQueryHandler>();

        // Supplier Handlers
        services.AddScoped<Domain.Contracts.Http.Commands.CreateSupplier.ICreateSupplierCommandHandler, Application.Http.Commands.CreateSupplier.CreateSupplierCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Commands.UpdateSupplier.IUpdateSupplierCommandHandler, Application.Http.Commands.UpdateSupplier.UpdateSupplierCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Commands.DeleteSupplier.IDeleteSupplierCommandHandler, Application.Http.Commands.DeleteSupplier.DeleteSupplierCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Queries.GetSupplier.IGetSupplierQueryHandler, Application.Http.Queries.GetSupplier.GetSupplierQueryHandler>();
        services.AddScoped<Domain.Contracts.Http.Queries.SearchSuppliers.ISearchSuppliersQueryHandler, Application.Http.Queries.SearchSuppliers.SearchSuppliersQueryHandler>();
        
        // Inventory Reservation & Decrement Handlers
        services.AddScoped<Domain.Contracts.Http.Commands.ReserveStockUnits.IReserveStockUnitsCommandHandler, Application.Http.Commands.ReserveStockUnits.ReserveStockUnitsCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Commands.ReleaseStockReservation.IReleaseStockReservationCommandHandler, Application.Http.Commands.ReleaseStockReservation.ReleaseStockReservationCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Commands.DecrementStockUnits.IDecrementStockUnitsCommandHandler, Application.Http.Commands.DecrementStockUnits.DecrementStockUnitsCommandHandler>();
        services.AddScoped<Application.Messaging.Handlers.IRestoreStockUnitsCommandHandler, Application.Http.Commands.RestoreStockUnits.RestoreStockUnitsCommandHandler>();
        
        //Azure Storage Configuration
        services.AddAzureClients(cfg =>
        {
            string azBlobClientStorageConnection = Environment.GetEnvironmentVariable(SharedConnectionStringEnvironmentVariableName.AzureBlobStorage) ?? string.Empty;

            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == Environments.Production)
            {

                Uri blobClientStorageConnectionString = new Uri(azBlobClientStorageConnection);
                cfg.UseCredential(new DefaultAzureCredential());
                cfg.AddBlobServiceClient(blobClientStorageConnectionString);
            }
            else
            {
                cfg.AddBlobServiceClient(azBlobClientStorageConnection);
            }
        });

        //Db Contexts
        services.AddDbContext<IStockContext, StockContext>();

        //Providers
        services.AddScoped<IStockDateTimeProvider, StockDateTimeProvider>();

        //Validators 
        services.AddScoped<AbstractValidator<AddImageToProductCommand>, AddImageToProductCommandValidator>();
        services.AddScoped<AbstractValidator<RemoveImageFromProductCommand>, RemoveImageFromProductCommandValidator>();

        services.AddScoped<AbstractValidator<CreateBrandCommand>, CreateBrandCommandValidator>();
        services.AddScoped<AbstractValidator<DeleteBrandCommand>, DeleteBrandCommandValidator>();
        services.AddScoped<AbstractValidator<UpdateBrandCommand>, UpdateBrandCommandValidator>();
        services.AddScoped<AbstractValidator<GetBrandQuery>, GetBrandQueryValidator>();
        services.AddScoped<AbstractValidator<SearchBrandQuery>, SearchBrandQueryValidator>();

        services.AddScoped<AbstractValidator<CreateMeasureUnitCommand>, CreateMeasureUnitCommandValidator>();
        services.AddScoped<AbstractValidator<DeleteMeasureUnitCommand>, DeleteMeasureUnitCommandValidator>();
        services.AddScoped<AbstractValidator<UpdateMeasureUnitCommand>, UpdateMeasureUnitCommandValidator>();
        services.AddScoped<AbstractValidator<GetMeasureUnitQuery>, GetMeasureUnitQueryValidator>();
        services.AddScoped<AbstractValidator<ListMeasureUnitsQuery>, ListMeasureUnitsQueryValidator>();

        services.AddScoped<AbstractValidator<CreateProductCommand>, CreateProductCommandValidator>();
        services.AddScoped<AbstractValidator<DeleteProductCommand>, DeleteProductCommandValidator>();
        services.AddScoped<AbstractValidator<UpdateProductCommand>, UpdateProductCommandValidator>();
        services.AddScoped<AbstractValidator<GetProductQuery>, GetProductQueryValidator>();
        services.AddScoped<AbstractValidator<SearchProductQuery>, SearchProductQueryValidator>();

        services.AddScoped<AbstractValidator<CreateProductTagCommand>, CreateProductTagCommandValidator>();
        services.AddScoped<AbstractValidator<UpdateProductTagCommand>, UpdateProductTagCommandValidator>();
        services.AddScoped<AbstractValidator<DeleteProductTagCommand>, DeleteProductTagCommandValidator>();
        services.AddScoped<AbstractValidator<GetProductTagQuery>, GetProductTagQueryValidator>();
        services.AddScoped<AbstractValidator<ListProductTagsQuery>, ListProductTagsQueryValidator>();

        // Supplier Validators
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.CreateSupplier.CreateSupplierCommand>, Application.Http.Commands.CreateSupplier.CreateSupplierCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.UpdateSupplier.UpdateSupplierCommand>, Application.Http.Commands.UpdateSupplier.UpdateSupplierCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.DeleteSupplier.DeleteSupplierCommand>, Application.Http.Commands.DeleteSupplier.DeleteSupplierCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Queries.GetSupplier.GetSupplierQuery>, Application.Http.Queries.GetSupplier.GetSupplierQueryValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Queries.SearchSuppliers.SearchSuppliersQuery>, Application.Http.Queries.SearchSuppliers.SearchSuppliersQueryValidator>();

        // Inventory Reservation & Decrement Validators
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.ReserveStockUnits.ReserveStockUnitsCommand>, Application.Http.Commands.ReserveStockUnits.ReserveStockUnitsCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.ReleaseStockReservation.ReleaseStockReservationCommand>, Application.Http.Commands.ReleaseStockReservation.ReleaseStockReservationCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.DecrementStockUnits.DecrementStockUnitsCommand>, Application.Http.Commands.DecrementStockUnits.DecrementStockUnitsCommandValidator>();

        // Restock Orders Validators
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.RestockOrders.CreateRestockOrderCommand>, Application.Http.Commands.RestockOrders.CreateRestockOrderCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.RestockOrders.CancelRestockOrderCommand>, Application.Http.Commands.RestockOrders.CancelRestockOrderCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.RestockOrders.SendDemandMessageCommand>, Application.Http.Commands.RestockOrders.SendDemandMessageCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.RestockOrders.ReceiveRestockShipmentCommand>, Application.Http.Commands.RestockOrders.ReceiveRestockShipmentCommandValidator>();
        services.AddScoped<Application.Http.Queries.RestockOrders.ISearchRestockOrders, Application.Http.Queries.RestockOrders.SearchRestockOrdersQueryHandler>();
        services.AddScoped<Application.Http.Queries.RestockOrders.IGetRestockOrder, Application.Http.Queries.RestockOrders.GetRestockOrderQueryHandler>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Queries.RestockOrders.SearchRestockOrdersQuery>, Application.Http.Queries.RestockOrders.SearchRestockOrdersQueryValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Queries.RestockOrders.GetRestockOrderQuery>, Application.Http.Queries.RestockOrders.GetRestockOrderQueryValidator>();

        return services;
    }

    public static void IncludeHandlers(WolverineOptions options)
    {
        options.Discovery.IncludeType<Application.Messaging.Handlers.StockIntegrationCommandHandlers>();
        options.Discovery.IncludeType<Application.Messaging.Handlers.StockCatalogueCommandHandlers>();
        options.CodeGeneration.AlwaysUseServiceLocationFor<ICreateBrandCommandHandler>();
        options.CodeGeneration.AlwaysUseServiceLocationFor<ICreateProductCommandHandler>();
    }

    public static IMvcBuilder AddStockControllers(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.AddApplicationPart(Assembly.GetExecutingAssembly());

        return mvcBuilder;
    }

    public static WebApplication RunStockMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IStockContext>();
        context.Database.Migrate();

        return app;
    }
}
