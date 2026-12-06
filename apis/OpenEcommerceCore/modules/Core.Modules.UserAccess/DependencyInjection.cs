using System.Reflection;
using Core.Modules.UserAccess.Application.Http.Commands.Administrators.CreateAdministrator;
using Core.Modules.UserAccess.Application.Http.Commands.Administrators.DeleteAdministrator;
using Core.Modules.UserAccess.Application.Http.Commands.Administrators.UpdateAdministrator;
using Core.Modules.UserAccess.Application.Http.Commands.Collaborators.CreateCollaboratorSession;
using Core.Modules.UserAccess.Application.Http.Queries.Administrators.ListAdministrators;
using Core.Modules.UserAccess.Application.Messaging.Commands.Auth;
using Core.Modules.UserAccess.Application.Messaging.Commands.Collaborators;
using Core.Modules.UserAccess.Application.Messaging.Queries.Administrators;
using Core.Modules.UserAccess.Application.Messaging.Queries.Collaborators;
using Core.Modules.UserAccess.Application.Services;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.DynamicData.Resolvers;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.CreateAdministrator;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.DeleteAdministrator;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.UpdateAdministrator;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Collaborators.CreateCollaboratorSession;
using Core.Modules.UserAccess.Domain.Contracts.Http.Queries.Administrators.ListAdministrators;
using Core.Modules.UserAccess.Domain.Contracts.Providers;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Core.Modules.UserAccess.Infrastructure.DynamicData;
using Core.Modules.UserAccess.Infrastructure.Contexts;
using Core.Modules.UserAccess.Infrastructure.Providers;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Modules.UserAccess;

public static class DependencyInjection
{
    public static IServiceCollection RegisterUserAccessModule(this IServiceCollection services)
    {
        //HTTP Handlers
        services.AddScoped<Domain.Contracts.Http.Commands.Administrators.CreateAdministrator.ICreateAdministratorCommandHandler, Application.Http.Commands.Administrators.CreateAdministrator.CreateAdministratorCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Commands.Administrators.UpdateAdministrator.IUpdateAdministratorCommandHandler, Application.Http.Commands.Administrators.UpdateAdministrator.UpdateAdministratorCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Commands.Administrators.DeleteAdministrator.IDeleteAdministratorCommandHandler, Application.Http.Commands.Administrators.DeleteAdministrator.DeleteAdministratorCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Commands.Clients.CreateClientSession.ICreateClientSessionCommandHandler, Application.Http.Commands.Clients.CreateClientSession.CreateClientSessionCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Commands.Clients.SignUpClient.ISignUpClientCommandHandler, Application.Http.Commands.Clients.SignUpClient.SignUpClientCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Commands.Collaborators.CreateCollaboratorSession.ICreateCollaboratorSessionCommandHandler, Application.Http.Commands.Collaborators.CreateCollaboratorSession.CreateCollaboratorSessionCommandHandler>();
        services.AddScoped<Domain.Contracts.Http.Queries.Administrators.ListAdministrators.IListAdministratorsQueryHandler, Application.Http.Queries.Administrators.ListAdministrators.ListAdministratorsQueryHandler>();
        services.AddScoped<Domain.Contracts.Http.Queries.Auth.GetPermissions.IGetPermissionsQueryHandler, Application.Http.Queries.Auth.GetPermissionsQueryHandler>();

        //Db Contexts
        services.AddScoped<IUserAccessContext, UserAccessContext>();

        //Providers
        services.AddScoped<IUserAccessDateTimeProvider, UserAccessDateTimeProvider>();
        services.AddScoped<IIdentityProviderAdminGateway, KeycloakAdminGateway>();

        //Services
        services.AddScoped<ISecurityService, SecurityService>();
       
        //Dynamic Data
        services.AddScoped<ICurrentCollaboratorAsyncResolver, CurrentCollaboratorAsyncResolver>();
        
        //Validators 
        services.AddScoped<AbstractValidator<CreateCollaboratorSessionCommand>, CreateCollaboratorSessionCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.Clients.CreateClientSession.CreateClientSessionCommand>, Application.Http.Commands.Clients.CreateClientSession.CreateClientSessionCommandValidator>();
        services.AddScoped<AbstractValidator<Domain.Contracts.Http.Commands.Clients.SignUpClient.SignUpClientCommand>, Application.Http.Commands.Clients.SignUpClient.SignUpClientCommandValidator>();

        services.AddScoped<AbstractValidator<CreateAdministratorCommand>, CreateAdministratorCommandValidator>();
        services.AddScoped<AbstractValidator<UpdateAdministratorCommand>, UpdateAdministratorCommandValidator>();
        services.AddScoped<AbstractValidator<DeleteAdministratorCommand>, DeleteAdministratorCommandValidator>();

        services.AddScoped<AbstractValidator<ListAdministratorsQuery>, ListAdministratorsQueryValidator>();

        //Messaging Handlers
        services.AddScoped<Domain.Contracts.Messaging.Commands.Auth.IAuthenticateClientCommandHandler, Application.Messaging.Commands.Auth.AuthenticateClientCommandHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Commands.Auth.IAuthenticateCollaboratorForSectorCommandHandler, Application.Messaging.Commands.Auth.AuthenticateCollaboratorForSectorCommandHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Commands.Clients.ICreateClientCommandHandler, Application.Messaging.Commands.Clients.CreateClientCommandHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Commands.Collaborators.ICreateCollaboratorCommandHandler, Application.Messaging.Commands.Collaborators.CreateCollaboratorCommandHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Commands.Collaborators.IUpdateCollaboratorCommandHandler, Application.Messaging.Commands.Collaborators.UpdateCollaboratorCommandHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Commands.Collaborators.IDeleteCollaboratorCommandHandler, Application.Messaging.Commands.Collaborators.DeleteCollaboratorCommandHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Commands.Collaborators.IAddCollaboratorSectorsCommandHandler, Application.Messaging.Commands.Collaborators.AddCollaboratorSectorsCommandHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Commands.Collaborators.IRemoveCollaboratorSectorCommandHandler, Application.Messaging.Commands.Collaborators.RemoveCollaboratorSectorCommandHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Queries.Administrators.IGetAdministratorsIdsQueryHandler, Application.Messaging.Queries.Administrators.GetAdministratorsIdsQueryHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Queries.Collaborators.IGetCollaboratorIsAdminQueryHandler, Application.Messaging.Queries.Collaborators.GetCollaboratorIsAdminQueryHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Queries.Collaborators.IGetCollaboratorIsDeletedQueryHandler, Application.Messaging.Queries.Collaborators.GetCollaboratorIsDeletedQueryHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Queries.Collaborators.IGetCollaboratorsIdsFromSectorQueryHandler, Application.Messaging.Queries.Collaborators.GetCollaboratorsIdsFromSectorQueryHandler>();
        services.AddScoped<Domain.Contracts.Messaging.Queries.Collaborators.IGetDeletedCollaboratorsIdsQueryHandler, Application.Messaging.Queries.Collaborators.GetDeletedCollaboratorsIdsQueryHandler>();
            
        return services;
    }

    public static IMvcBuilder AddUserAccessControllers(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.AddApplicationPart(Assembly.GetExecutingAssembly());

        return mvcBuilder;
    }

    public static WebApplication RunUserAccessMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IUserAccessContext>();
        context.Database.Migrate();

        return app;
    }
}