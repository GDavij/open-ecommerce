using Amazon.Runtime;
using Microsoft.AspNetCore.Authentication;
using Amazon.SimpleNotificationService;
using Amazon.SQS;
using Core.Modules.Audit;
using Core.Modules.Customers;
using Core.Modules.Finance;
using Core.Modules.HumanResources;
using Core.Modules.Ordering;
using Core.Modules.Shared;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Messaging.Brokers;
using Core.Modules.Shared.MultiTenancy;
using Core.Modules.Shared.Observability;
using Core.Modules.Shared.Services;
using Core.Modules.Shared.Developer;
using Core.Modules.Stock;
using Core.Modules.Stock.Infrastructure;
using Core.Modules.UserAccess;
using Core.Modules.Shipping;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Infrastructure;
using Core.Modules.Invoicing;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Infrastructure;
using Core.Modules.Ordering.Infrastructure;
using Core.API.Procurement;
using Core.API.Storefront;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Contracts.SearchContracts;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.JobApplications.SearchJobApplications;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Shipping.Application.Commands;
using Core.Modules.Shipping.API.Hubs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Npgsql;
using OpenTelemetry.Contrib.Extensions.AWSXRay.Resources;
using OpenTelemetry.Contrib.Extensions.AWSXRay.Trace;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Wolverine;
using Wolverine.AmazonSqs;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

LocalPostgresEnvironment.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers()
    .AddUserAccessControllers()
    .AddStockControllers()
    .AddHumanResourcesControllers()
    .AddCustomersControllers()
    .AddOrderingControllers()
    .AddFinanceControllers()
    .AddAuditControllers()
    .AddShippingControllers()
    .AddInvoicingControllers();

builder.Services.AddSignalR();
builder.Services.AddScoped<StorefrontCheckoutOrchestrator>();
builder.Services.AddScoped<RestockRequisitionOrchestrator>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.SetIsOriginAllowed(origin =>
            {
                if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                    return false;

                if (builder.Environment.IsDevelopment())
                    return uri.Host is "localhost" or "127.0.0.1";

                var configured = Environment.GetEnvironmentVariable("OPEN_ECOMMERCE_CORS_ORIGINS");
                if (string.IsNullOrWhiteSpace(configured))
                    return false;

                return configured.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Contains(origin, StringComparer.OrdinalIgnoreCase);
            })
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});
    
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Open Ecommerce Core API",
        Description = "Enterprise E-Commerce, PIM, Staff IAM & Back-Office ERP/CRM Platform API. Fully compatible with Bruno API Client and OpenAPI v3."
    });
   
    options.DocInclusionPredicate((docName, apiDescription) => apiDescription.GroupName == docName);

    // Include all generated XML documentation files from all modules
    var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml");
    foreach (var xmlFile in xmlFiles)
    {
        options.IncludeXmlComments(xmlFile, includeControllerXmlComments: true);
    }

    // Configure JWT Bearer authorization in OpenAPI spec for Bruno and Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below. Example: 'Bearer eyJhbGciOi...'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Http Context Accessor 
builder.Services.AddHttpContextAccessor();

// Authentication & OIDC Bearer
var authentication = builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "OpenEcommerce";
    options.DefaultChallengeScheme = "OpenEcommerce";
})
.AddPolicyScheme("OpenEcommerce", "OpenEcommerce", options =>
{
    options.ForwardDefaultSelector = context =>
    {
        var header = context.Request.Headers.Authorization.ToString();
        if (KeycloakAccessToken.SuiteTokenEnabled && header == $"Bearer {DevelopmentTokenAuthHandler.Token}")
        {
            return DevelopmentTokenAuthHandler.SchemeName;
        }

        return JwtBearerDefaults.AuthenticationScheme;
    };
})
.AddJwtBearer(options =>
{
    var authority = Environment.GetEnvironmentVariable("OIDC_AUTHORITY") ?? KeycloakAccessToken.DefaultAuthority;
    var audience = Environment.GetEnvironmentVariable("OIDC_AUDIENCE") ?? KeycloakAccessToken.DefaultAudience;
    var metadata = Environment.GetEnvironmentVariable("OIDC_METADATA_ADDRESS");
    var requireHttps = Environment.GetEnvironmentVariable("OIDC_REQUIRE_HTTPS_METADATA") == "true";

    options.Authority = authority;
    options.Audience = audience;
    options.RequireHttpsMetadata = requireHttps;
    options.MapInboundClaims = false;
    if (!string.IsNullOrWhiteSpace(metadata))
        options.MetadataAddress = metadata;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = authority,
        ValidAudience = audience,
        NameClaimType = "preferred_username",
        RoleClaimType = "roles"
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/tracking"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        },
        OnTokenValidated = KeycloakAccessToken.MapClaims
    };
});

if (KeycloakAccessToken.SuiteTokenEnabled)
{
    authentication.AddScheme<AuthenticationSchemeOptions, DevelopmentTokenAuthHandler>(
        DevelopmentTokenAuthHandler.SchemeName,
        _ => { });
}

// Fine-grained policy-based authorization
builder.Services.AddAuthorization(Core.API.Security.WorkspaceAccessRules.Configure);

// Cloud Observability Resolution (AWS CloudWatch & X-Ray or OpenTelemetry)
var awsObservability = AwsObservabilityConfigurator.Resolve();

// When debugging locally (or in Testing), keep telemetry local unless explicitly forced via ENABLE_AWS_OBSERVABILITY=true
var forceAwsObservability = string.Equals(Environment.GetEnvironmentVariable("ENABLE_AWS_OBSERVABILITY"), "true", StringComparison.OrdinalIgnoreCase);
var enableAwsObservability = awsObservability.Enabled && (!builder.Environment.IsDevelopment() || forceAwsObservability) && !builder.Environment.IsEnvironment("Testing");

if (enableAwsObservability)
{
    var awsLoggerConfig = new AWS.Logger.AWSLoggerConfig
    {
        Region = awsObservability.Region,
        LogGroup = awsObservability.LogGroup,
        LogStreamNamePrefix = awsObservability.LogStreamPrefix
    };
    builder.Logging.AddAWSProvider(awsLoggerConfig);
}

// Dual Broker Resolution via Shared Abstraction (RabbitMQ vs AWS SQS/SNS vs InMemory)
var brokerConfigurator = new MessageBrokerConfigurator();
var brokerOptions = brokerConfigurator.ResolveOptions();

// If custom AWS endpoint is set (LocalStack / Moto / custom AWS gateway), register configured clients
if (!string.IsNullOrWhiteSpace(brokerOptions.AwsServiceUrl))
{
    var credentials = new BasicAWSCredentials("test", "test");

    var sqsConfig = new AmazonSQSConfig
    {
        ServiceURL = brokerOptions.AwsServiceUrl,
        AuthenticationRegion = brokerOptions.AwsRegion ?? "us-east-1"
    };
    builder.Services.AddSingleton<IAmazonSQS>(new AmazonSQSClient(credentials, sqsConfig));

    var snsConfig = new AmazonSimpleNotificationServiceConfig
    {
        ServiceURL = brokerOptions.AwsServiceUrl,
        AuthenticationRegion = brokerOptions.AwsRegion ?? "us-east-1"
    };
    builder.Services.AddSingleton<IAmazonSimpleNotificationService>(new AmazonSimpleNotificationServiceClient(credentials, snsConfig));
}

builder.Host.UseWolverine(opts =>
{
    opts.Discovery.IncludeAssembly(typeof(Core.Modules.UserAccess.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Core.Modules.Stock.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Core.Modules.HumanResources.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Core.Modules.Customers.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Core.Modules.Ordering.DependencyInjection).Assembly);
    Core.Modules.Stock.DependencyInjection.IncludeHandlers(opts);
    opts.Discovery.IncludeAssembly(typeof(Core.Modules.Finance.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Core.Modules.Audit.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Core.Modules.Shipping.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Core.Modules.Invoicing.DependencyInjection).Assembly);
    opts.Discovery.IncludeType<Core.Modules.Invoicing.Application.Handlers.InvoicingHandler>();
    opts.Discovery.IncludeType<Core.Modules.Invoicing.Application.Handlers.TaxRateHandler>();
    opts.Discovery.IncludeType<Core.Modules.Invoicing.Application.Handlers.FiscalAuditHandler>();
    opts.Discovery.IncludeType<Core.Modules.Invoicing.Application.Handlers.MlFiscalValidationHandler>();
    opts.Discovery.IncludeType<Core.Modules.UserAccess.Application.Messaging.Queries.UserAccessQueryHandlers>();
    opts.Discovery.IncludeType<Core.Modules.UserAccess.Application.UseCases.Http.Governance.UserAccessGovernanceHandlers>();
    opts.Discovery.IncludeType<Core.Modules.Customers.Application.UseCases.Http.Governance.CustomersGovernanceHandlers>();
    opts.Discovery.IncludeType<Core.Modules.HumanResources.Application.Messaging.HumanResourcesQueryHandlers>();
    opts.Discovery.IncludeType<Core.Modules.HumanResources.Application.Http.Commands.Collaborators.UpdateGovernanceCollaborator.HumanResourcesGovernanceHandlers>();
    opts.Discovery.IncludeType<Core.Modules.UserAccess.Application.Messaging.Commands.Collaborators.UserAccessCollaboratorHandlers>();
    opts.Discovery.IncludeType<Core.Modules.Shipping.Application.Handlers.ShippingHandler>();
    opts.Discovery.IncludeType<Core.Modules.Shipping.Application.Commands.OrderShipmentCommands>();
    opts.Discovery.IncludeType<Core.Modules.Shipping.Application.Consumers.OrderPaidFulfillmentConsumer>();
    opts.Discovery.IncludeType<Core.Modules.Shipping.Application.Consumers.DriverRegisteredConsumer>();
    opts.Discovery.IncludeType<Core.Modules.Finance.Application.TreasuryHandlers>();
    opts.Discovery.IncludeType<Core.Modules.Finance.Application.FinanceInvoicesHandlers>();
    opts.Discovery.IncludeType<Core.Modules.Finance.Application.FinanceAuthorizationsHandlers>();
    opts.Discovery.IncludeType<Core.Modules.Finance.Application.FinanceBudgetHandlers>();

    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators.ISearchCollaboratorsQueryHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators.ICreateCollaboratorCommandHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Administrators.IGetAdministratorsIdsQueryHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Collaborators.IGetCollaboratorIsAdminQueryHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Collaborators.IGetCollaboratorIsDeletedQueryHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Collaborators.IGetCollaboratorsIdsFromSectorQueryHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Collaborators.IGetDeletedCollaboratorsIdsQueryHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.Stock.Domain.Contracts.Http.Commands.ReserveStockUnits.IReserveStockUnitsCommandHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.Stock.Domain.Contracts.Http.Commands.ReleaseStockReservation.IReleaseStockReservationCommandHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.Stock.Domain.Contracts.Http.Commands.DecrementStockUnits.IDecrementStockUnitsCommandHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.Stock.Application.Messaging.Handlers.IRestoreStockUnitsCommandHandler>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.Shipping.Infrastructure.Persistence.IShippingContext>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.Invoicing.Infrastructure.Persistence.IInvoicingContext>();
    opts.CodeGeneration.AlwaysUseServiceLocationFor<Core.Modules.Finance.Infrastructure.Persistence.IFinanceContext>();

    opts.UseEntityFrameworkCoreTransactions();
    opts.Policies.AutoApplyTransactions();
    opts.LocalQueueFor<Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators.DriverRegisteredIntegrationEvent>().UseDurableInbox();

    // Dual Message Broker Transport Switch (AWS SQS/SNS vs RabbitMQ vs InMemory)
    switch (brokerOptions.Provider)
    {
        case MessageBrokerType.AmazonSqs:
            if (!string.IsNullOrWhiteSpace(brokerOptions.AwsServiceUrl))
            {
                opts.UseAmazonSqsTransportWithClientFromContainer(sp => sp.GetRequiredService<IAmazonSQS>()).AutoProvision();
            }
            else if (brokerOptions.LocalStackPort.HasValue)
            {
                opts.UseAmazonSqsTransportLocally(brokerOptions.LocalStackPort.Value).AutoProvision();
            }
            else
            {
                var sqs = opts.ConfigureAmazonSqsTransport();
                if (builder.Environment.IsDevelopment())
                {
                    sqs.UseLocalStackIfDevelopment(4566);
                }
                if (brokerOptions.AutoProvision)
                {
                    sqs.AutoProvision();
                }
            }
            break;

        case MessageBrokerType.RabbitMQ:
            if (!string.IsNullOrEmpty(brokerOptions.RabbitMqConnectionString))
            {
                opts.UseRabbitMq(new Uri(brokerOptions.RabbitMqConnectionString)).AutoProvision();
            }
            break;

        case MessageBrokerType.InMemory:
        default:
            // In-memory loopback handles all messages directly
            break;
    }

    var hrConnection = Environment.GetEnvironmentVariable("HUMAN_RESOURCES_POSTGRES_DATABASE");
    if (!string.IsNullOrWhiteSpace(hrConnection))
    {
        opts.PersistMessagesWithPostgresql(
                hrConnection.Replace("dev-postgres-db", "localhost"),
                "wolverine_messages",
                Wolverine.Persistence.Durability.MessageStoreRole.Ancillary)
            .Enroll<Core.Modules.HumanResources.Infrastructure.Contexts.HumanResourcesContext>();
    }

    var pgConnectionStr = Environment.GetEnvironmentVariable("STOCK_POSTGRES_DATABASE")
                          ?? Environment.GetEnvironmentVariable("USER_ACCESS_POSTGRES_DATABASE");
    if (!string.IsNullOrEmpty(pgConnectionStr))
    {
        opts.PersistMessagesWithPostgresql(pgConnectionStr.Replace("dev-postgres-db", "localhost"), "wolverine_messages");
    }
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<ScenarioControl.IScenarioControl>(sp =>
{
    var configured = sp.GetRequiredService<IConfiguration>()["ScenarioDoubles:Database"];
    var path = string.IsNullOrWhiteSpace(configured)
        ? ScenarioControl.ScenarioControlPaths.DefaultPath
        : configured;
    return new ScenarioControl.SqliteScenarioControl(path);
});
builder.Services.AddHttpClient(ScenarioControl.ScenarioServices.PaymentClient, (sp, client) =>
    ScenarioControl.ScenarioDoubleEndpoints.Configure(sp.GetRequiredService<IConfiguration>(), client, "ScenarioDoubles:Payment", "http://127.0.0.1:5071"));
builder.Services.AddHttpClient(ScenarioControl.ScenarioServices.LogisticsClient, (sp, client) =>
    ScenarioControl.ScenarioDoubleEndpoints.Configure(sp.GetRequiredService<IConfiguration>(), client, "ScenarioDoubles:Logistics", "http://127.0.0.1:5072"));
builder.Services.AddHttpClient(ScenarioControl.ScenarioServices.ApprovalClient, (sp, client) =>
    ScenarioControl.ScenarioDoubleEndpoints.Configure(sp.GetRequiredService<IConfiguration>(), client, "ScenarioDoubles:Approval", "http://127.0.0.1:5073"));

builder.Services.RegisterSharedModule();
builder.Services.RegisterUserAccessModule();
builder.Services.RegisterStockModule();
builder.Services.RegisterHumanResourcesModule();
builder.Services.RegisterCustomersModule();
builder.Services.RegisterOrderingModule();
builder.Services.RegisterFinanceModule();
builder.Services.RegisterAuditModule();
builder.Services.RegisterShippingModule();
builder.Services.RegisterInvoicingModule();

// OpenTelemetry & Observability configuration
var otelServiceName = builder.Configuration["OTEL_SERVICE_NAME"] 
    ?? Environment.GetEnvironmentVariable("OTEL_SERVICE_NAME") 
    ?? "OpenEcommerce.Core.API";

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource =>
    {
        resource
            .AddService(serviceName: otelServiceName, serviceVersion: "1.0.0")
            .AddAttributes(new Dictionary<string, object>
            {
                ["deployment.environment"] = builder.Environment.EnvironmentName,
                ["host.name"] = Environment.MachineName
            });

        // Auto-detect AWS ECS Fargate container metadata when running in cloud
        if (enableAwsObservability && awsObservability.EnableEcsResourceDetector)
        {
            resource.AddDetector(new AWSECSResourceDetector());
        }
    })
    .WithTracing(tracing =>
    {
        // AWS X-Ray formatted trace IDs for CloudWatch ServiceLens / AWS X-Ray APM
        if (enableAwsObservability && awsObservability.EnableXRayTraceId)
        {
            tracing.AddXRayTraceId();
        }

        tracing
            .AddAspNetCoreInstrumentation(options =>
            {
                options.RecordException = true;
            })
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation()
            .AddNpgsql()
            .AddSource("Wolverine");

        var otlpEndpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]
            ?? Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT")
            ?? (enableAwsObservability ? awsObservability.OtlpEndpoint : null);

        if (!string.IsNullOrWhiteSpace(otlpEndpoint))
        {
            tracing.AddOtlpExporter(otlpOptions =>
            {
                otlpOptions.Endpoint = new Uri(otlpEndpoint);
            });
        }
        else
        {
            tracing.AddOtlpExporter();
        }
    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddMeter("Wolverine")
            .AddPrometheusExporter();
    });

// When running on AWS, configure composite text map propagator for AWS X-Ray + W3C TraceContext
if (enableAwsObservability)
{
    OpenTelemetry.Sdk.SetDefaultTextMapPropagator(
        new OpenTelemetry.Context.Propagation.CompositeTextMapPropagator(
        [
            new OpenTelemetry.Context.Propagation.TraceContextPropagator(),
            new AWSXRayPropagator(),
            new OpenTelemetry.Context.Propagation.BaggagePropagator()
        ]));
}

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(opt =>
{
    opt.DocumentTitle = "Open Ecommerce Core API Swagger Docs";
});

bool autoSeed = args.Contains("--seed") || Environment.GetEnvironmentVariable("SEED_DATABASE") == "true";

try
{
    app.RunOrderingMigrations(autoSeed);
    app.RunFinanceMigrations();
    app.RunShippingMigrations(autoSeed);
    app.RunInvoicingMigrations(autoSeed);
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Ordering, Finance, Shipping, and Invoicing schemas ensured at startup.");
}

if (!app.Environment.IsEnvironment("Testing"))
{
    void TryMigrate(string moduleName, Action migrate)
    {
        try
        {
            migrate();
        }
        catch (Exception ex)
        {
            app.Logger.LogWarning(ex, "{Module} migrations could not be automatically applied at startup.", moduleName);
        }
    }

    TryMigrate("Stock", () => app.RunStockMigrations());
    TryMigrate("UserAccess", () => app.RunUserAccessMigrations());
    TryMigrate("HumanResources", () => app.RunHumanResourcesMigrations());
    TryMigrate("Customers", () => app.RunCustomersMigrations());
}

try { app.RunAuditMigrations(); }
catch (Exception ex) { app.Logger.LogWarning(ex, "Audit ledger schema could not be ensured at startup."); }

app.UseCors();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers().RequireAuthorization(AuthPolicies.ProfileBoundary);
app.MapHub<TrackingHub>("/hubs/tracking").RequireAuthorization(AuthPolicies.ShippingManage);

// The API validates the issuer signature/audience/lifetime before describing the account.
app.MapGet("/api/system/v1/Session", (System.Security.Claims.ClaimsPrincipal user, HttpContext context) =>
{
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.Pragma = "no-cache";
    var subject = user.FindFirst("sub")?.Value ?? user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrWhiteSpace(subject)) return Results.Unauthorized();
    return Results.Ok(new Core.API.Security.AccountSessionResponse(
        subject, user.FindFirst("iss")?.Value ?? string.Empty,
        user.FindFirst("name")?.Value ?? user.Identity?.Name ?? "Signed-in account",
        user.FindFirst("email")?.Value ?? user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty,
        BuiltInRoles.All.Where(user.IsInRole).ToArray()));
}).RequireAuthorization(AuthPolicies.AccountSession)
  .WithGroupName(SwaggerApiGroups.V1)
  .Produces<Core.API.Security.AccountSessionResponse>(StatusCodes.Status200OK)
  .Produces(StatusCodes.Status401Unauthorized);

// System Database Seed, Reset, and Status
app.MapPost("/api/system/v1/Database/seed", (
    IShippingContext shippingContext,
    IInvoicingContext invoicingContext,
    IServiceProvider serviceProvider) =>
{
    OrderingDataSeeder.Seed(serviceProvider);
    ShippingDataSeeder.Seed(shippingContext);
    InvoicingDataSeeder.Seed(invoicingContext);
    StockDataSeeder.Seed(serviceProvider);
    return Results.Ok(new { message = "Enterprise database seeded successfully", seededAt = DateTime.UtcNow });
}).RequireAuthorization(AuthPolicies.PlatformOperate);

app.MapPost("/api/system/v1/Database/reset", (
    IShippingContext shippingContext,
    IInvoicingContext invoicingContext,
    IServiceProvider serviceProvider) =>
{
    ShippingDataSeeder.Purge(shippingContext);
    InvoicingDataSeeder.Purge(invoicingContext);
    OrderingDataSeeder.Purge(serviceProvider);
    StockDataSeeder.Purge(serviceProvider);
    return Results.Ok(new { message = "Enterprise database reset to clean empty state", purgedAt = DateTime.UtcNow });
}).RequireAuthorization(AuthPolicies.PlatformOperate);

app.MapGet("/api/system/v1/Database/status", (
    IShippingContext shippingContext,
    IInvoicingContext invoicingContext,
    IServiceProvider serviceProvider) =>
{
    var shipmentsCount = shippingContext.Shipments.Count();
    var hubsCount = shippingContext.LogisticsHubs.Count();
    var manifestsCount = shippingContext.DeliveryManifests.Count();
    var invoicesCount = invoicingContext.FiscalInvoices.Count();
    var ordersCount = OrderingDataSeeder.GetOrderCount(serviceProvider);
    var stockItemsCount = StockDataSeeder.GetStockCount(serviceProvider);

    return Results.Ok(new
    {
        isEmpty = (shipmentsCount + invoicesCount + ordersCount + stockItemsCount) == 0,
        shipments = shipmentsCount,
        logisticsHubs = hubsCount,
        deliveryManifests = manifestsCount,
        invoices = invoicesCount,
        orders = ordersCount,
        stockItems = stockItemsCount
    });
}).RequireAuthorization(AuthPolicies.PlatformOperate);

// Stock Catalog & Warehouse Inventory Endpoints
app.MapGet("/api/stock/v1/Catalog", (IServiceProvider serviceProvider) =>
{
    var summary = StockDataSeeder.GetCatalogSummary(serviceProvider);
    return Results.Ok(summary);
}).RequireAuthorization(AuthPolicies.StockRead);

app.MapPost("/api/stock/v1/Catalog/{id:guid}/adjust-stock", (Guid id, [Microsoft.AspNetCore.Mvc.FromBody] AdjustStockRequest request, IServiceProvider serviceProvider) =>
{
    var success = StockDataSeeder.AdjustStock(serviceProvider, id, request.Delta);
    if (!success) return Results.NotFound(new { message = $"Product with id '{id}' was not found in stock." });
    var summary = StockDataSeeder.GetCatalogSummary(serviceProvider);
    return Results.Ok(summary);
}).RequireAuthorization(AuthPolicies.StockManage);

// --- SaaS Platform: Multi-Tenancy Endpoints (owned by Core.API/Controllers/TenantsController.cs) ---

// --- SaaS Platform: Subscriptions & Billing ---
app.MapGet("/api/saas/v1/Subscriptions/current", (ISaasPlatformService saas) => Results.Ok(saas.GetSubscriptionStatus())).RequireAuthorization(AuthPolicies.BillingManage);
app.MapGet("/api/saas/v1/Subscriptions/plans", (ISaasPlatformService saas) => Results.Ok(saas.GetPlans())).RequireAuthorization(AuthPolicies.BillingManage);
app.MapPost("/api/saas/v1/Subscriptions/upgrade", ([Microsoft.AspNetCore.Mvc.FromBody] UpgradePlanRequest req, ISaasPlatformService saas) => Results.Ok(saas.UpgradePlan(req.Tier))).RequireAuthorization(AuthPolicies.BillingManage);

// --- SaaS Platform: Developer API Keys ---
app.MapGet("/api/developer/v1/ApiKeys", (ISaasPlatformService saas) => Results.Ok(saas.GetApiKeys())).RequireAuthorization(AuthPolicies.DeveloperManage);
app.MapPost("/api/developer/v1/ApiKeys", ([Microsoft.AspNetCore.Mvc.FromBody] CreateApiKeyRequest req, ISaasPlatformService saas) =>
{
    var res = saas.CreateApiKey(req.Name, req.Scopes);
    return Results.Ok(new { keyInfo = res.KeyInfo, rawSecret = res.RawSecret });
}).RequireAuthorization(AuthPolicies.DeveloperManage);
app.MapDelete("/api/developer/v1/ApiKeys/{id}", (string id, ISaasPlatformService saas) => Results.Ok(new { success = saas.RevokeApiKey(id) })).RequireAuthorization(AuthPolicies.DeveloperManage);

// --- SaaS Platform: Developer Webhooks ---
app.MapGet("/api/developer/v1/Webhooks", (ISaasPlatformService saas) => Results.Ok(saas.GetWebhooks())).RequireAuthorization(AuthPolicies.DeveloperManage);
app.MapPost("/api/developer/v1/Webhooks", ([Microsoft.AspNetCore.Mvc.FromBody] CreateWebhookRequest req, ISaasPlatformService saas) => Results.Ok(saas.CreateWebhook(req.Url, req.Events))).RequireAuthorization(AuthPolicies.DeveloperManage);
app.MapDelete("/api/developer/v1/Webhooks/{id}", (string id, ISaasPlatformService saas) => Results.Ok(new { success = saas.DeleteWebhook(id) })).RequireAuthorization(AuthPolicies.DeveloperManage);
app.MapPost("/api/developer/v1/Webhooks/{id}/test", (string id, [Microsoft.AspNetCore.Mvc.FromBody] TestWebhookRequest req, ISaasPlatformService saas) => Results.Ok(saas.DispatchTestWebhook(id, req.Event))).RequireAuthorization(AuthPolicies.DeveloperManage);
app.MapGet("/api/developer/v1/Webhooks/{id}/deliveries", (string id, ISaasPlatformService saas) => Results.Ok(saas.GetDeliveryLogs(id))).RequireAuthorization(AuthPolicies.DeveloperManage);

app.MapGet("/api/dashboard/v1/Overview", (IShippingContext shipping, IInvoicingContext invoicing, IServiceProvider services) => Results.Ok(new
{
    shipments = shipping.Shipments.Count(),
    activeShipments = shipping.Shipments.Count(s => s.Status != Core.Modules.Shipping.Domain.Enums.ShipmentStatus.Delivered),
    deliveredShipments = shipping.Shipments.Count(s => s.Status == Core.Modules.Shipping.Domain.Enums.ShipmentStatus.Delivered),
    invoices = invoicing.FiscalInvoices.Count(),
    orders = OrderingDataSeeder.GetOrderCount(services), stockItems = StockDataSeeder.GetStockCount(services)
})).RequireAuthorization(AuthPolicies.DashboardRead);

app.MapGet("/api/storefront/v1/Catalog", (IServiceProvider services) =>
{
    var catalog = StockDataSeeder.GetCatalogSummary(services);
    return Results.Ok(new { products = catalog.Products.Select(p => new { p.Id, p.Name, p.Description, p.SKU, p.EAN, p.Price, p.AvailableStock, p.Brand }) });
}).RequireAuthorization(AuthPolicies.StorefrontShop);

app.MapGet("/api/storefront/v1/Tracking/{trackingNumber}", async (string trackingNumber, System.Security.Claims.ClaimsPrincipal user, IMessageBus bus, Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations.IGetOrderByIdQueryHandler orders, CancellationToken cancellationToken) =>
{
    var email = user.FindFirst("email")?.Value ?? user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
    if (string.IsNullOrWhiteSpace(email)) return Results.Forbid();
    var tracking = await bus.InvokeAsync<Core.Modules.Shipping.Domain.Contracts.Http.Models.ShipmentTrackingResponse?>(
        new Core.Modules.Shipping.Domain.Contracts.Http.Queries.GetShipmentTrackingQuery { TrackingNumber = trackingNumber }, cancellationToken);
    if (tracking is null) return Results.NotFound();
    Core.Modules.Ordering.Domain.Contracts.Http.Models.OrderResponse order;
    try
    {
        order = await orders.Handle(
        new Core.Modules.Ordering.Domain.Contracts.Http.Commands.OrderOperations.GetOrderByIdQuery { OrderId = tracking.OrderId }, cancellationToken);
    }
    catch (Core.Modules.Ordering.Domain.Exceptions.OrderNotFoundException) { return Results.NotFound(); }
    if (order is null || order.CustomerId != StorefrontCheckoutOrchestrator.CustomerIdFor(email)) return Results.NotFound();
    return Results.Ok(new { tracking.TrackingNumber, tracking.Status, tracking.DeliveryVerificationCode, tracking.LastKnownLocation, tracking.RouteHistory });
}).RequireAuthorization(AuthPolicies.StorefrontShop);

// --- SaaS Platform: Storefront Shipping Quotes & B2C Checkout ---
app.MapPost("/api/storefront/v1/ShippingQuote", ([Microsoft.AspNetCore.Mvc.FromBody] ShippingQuoteRequest req, ISaasPlatformService saas) => Results.Ok(saas.CalculateShippingQuotes(req))).RequireAuthorization(AuthPolicies.StorefrontShop);
app.MapPost("/api/storefront/v1/Checkout", async ([Microsoft.AspNetCore.Mvc.FromBody] StorefrontCheckoutRequest req, System.Security.Claims.ClaimsPrincipal user, StorefrontCheckoutOrchestrator checkout, CancellationToken cancellationToken) =>
{
    if (!Core.API.Security.WorkspaceAccessRules.IsSuiteActor(user))
    {
        var email = user.FindFirst("email")?.Value ?? user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        if (string.IsNullOrWhiteSpace(email) || !string.Equals(email.Trim(), req.CustomerEmail?.Trim(), StringComparison.OrdinalIgnoreCase))
            return Results.Forbid();
    }
    var result = await checkout.Checkout(req, cancellationToken);
    return result.Success ? Results.Ok(result.Response) : Results.BadRequest(new { message = result.FailureReason });
}).RequireAuthorization(AuthPolicies.StorefrontShop);

app.MapGet("/api/showcase/v1/staff", async (Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators.ISearchCollaboratorsQueryHandler handler, CancellationToken cancellationToken) =>
{
    var people = await handler.Handle(new SearchCollaboratorsQuery(null, false, string.Empty), cancellationToken);
    return Results.Ok(people);
}).RequireAuthorization(AuthPolicies.HumanResourcesManage);
app.MapGet("/api/showcase/v1/contracts", async (Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Contracts.SearchContracts.ISearchContractsQueryHandler handler, CancellationToken cancellationToken) =>
{
    var page = await handler.Handle(new SearchContractsQuery(null, null, null, false, false, null, 1, string.Empty), cancellationToken);
    return Results.Ok(page.Page.Select(contract => new
    {
        id = contract.Id,
        collaboratorId = contract.CollaboratorId,
        collaboratorName = contract.CollaboratorName,
        name = contract.Name,
        sector = contract.Sector.ToString(),
        startDate = contract.StartDate,
        broken = contract.Broken,
        expired = contract.Expired
    }));
}).RequireAuthorization(AuthPolicies.HumanResourcesManage);
app.MapGet("/api/showcase/v1/applications", async (Core.Modules.HumanResources.Domain.Contracts.Http.Queries.JobApplications.SearchJobApplications.ISearchJobApplicationsQueryHandler handler, CancellationToken cancellationToken) =>
{
    var applications = await handler.Handle(new SearchJobApplicationsQuery(null, null, string.Empty), cancellationToken);
    return Results.Ok(applications.Select(application => new
    {
        id = application.Id,
        fullName = application.FullName,
        email = application.Email,
        phone = application.Phone,
        sector = application.Sector.ToString(),
        processStep = application.ProcessStep.ToString(),
        sentAt = application.SentAt
    }));
}).RequireAuthorization(AuthPolicies.HumanResourcesManage);
app.MapGet("/api/showcase/v1/couriers", async (IMessageBus bus, CancellationToken cancellationToken) =>
{
    var couriers = await bus.InvokeAsync<IReadOnlyList<CourierRosterItem>>(new ListCouriersQuery(), cancellationToken);
    return Results.Ok(couriers);
}).RequireAuthorization(AuthPolicies.CourierRosterManage);
app.MapGet("/api/showcase/v1/restock-orders", async (RestockRequisitionOrchestrator restock, CancellationToken cancellationToken) =>
{
    var orders = await restock.List(cancellationToken);
    return Results.Ok(orders);
}).RequireAuthorization(AuthPolicies.ProcurementRead);
app.MapPost("/api/showcase/v1/restock-orders", async ([Microsoft.AspNetCore.Mvc.FromBody] RestockRequisitionRequest request, RestockRequisitionOrchestrator restock, CancellationToken cancellationToken) =>
{
    var result = await restock.Create(request, cancellationToken);
    return result.Success ? Results.Ok(result.Order) : Results.BadRequest(new { message = result.FailureReason });
}).RequireAuthorization(AuthPolicies.StockManage);
app.MapPost("/api/showcase/v1/couriers/{id:guid}/active", async (Guid id, [Microsoft.AspNetCore.Mvc.FromBody] SetCourierActiveRequest request, IMessageBus bus, CancellationToken cancellationToken) =>
{
    var courier = await bus.InvokeAsync<CourierRosterItem?>(new SetCourierActiveCommand(id, request.Active), cancellationToken);
    return courier == null ? Results.NotFound() : Results.Ok(courier);
}).RequireAuthorization(AuthPolicies.CourierRosterManage);

// Observability: Prometheus metrics scraping endpoint
app.MapPrometheusScrapingEndpoint();

// Observability: Health check endpoint
if (app.Environment.IsDevelopment())
{
    app.MapGet("/api/system/v1/qa-integrations", () => Results.Ok(Core.Modules.Shared.Qa.MockedIntegrationCatalog.All))
        .RequireAuthorization(AuthPolicies.PlatformOperate);
}

if (KeycloakAccessToken.SuiteTokenEnabled)
{
    app.MapGet("/api/system/v1/dev-token", () => Results.Ok(new
    {
        token = DevelopmentTokenAuthHandler.Token,
        tokenType = "Bearer"
    }));
}

app.MapGet("/healthz", () => Results.Ok(new
{
    status = "Healthy",
    timestamp = DateTime.UtcNow,
    service = otelServiceName,
    broker = brokerOptions.Provider.ToString(),
    awsObservability = enableAwsObservability ? "Enabled" : "Disabled"
}));

app.Run();

public record AdjustStockRequest(int Delta, string? Reason);
public record UpgradePlanRequest(ESaasPlanTier Tier);
public record CreateApiKeyRequest(string Name, List<string> Scopes);
public record CreateWebhookRequest(string Url, List<string> Events);
public record TestWebhookRequest(string Event);
public record SetCourierActiveRequest(bool Active);
public record CreateTenantRequest(string Name, string Slug, ESaasPlanTier PlanTier = ESaasPlanTier.Starter, string? CustomDomain = null, string? ContactEmail = null);
public record UpdateTenantRequest(string Name, string? CustomDomain = null, string? ContactEmail = null, ESaasPlanTier? PlanTier = null);
public record SetTenantStatusRequest(ETenantStatus Status);
public partial class Program { }
