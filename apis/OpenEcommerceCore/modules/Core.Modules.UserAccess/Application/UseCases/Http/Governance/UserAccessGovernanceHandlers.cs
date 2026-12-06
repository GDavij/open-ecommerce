using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.UserAccess.Domain.Contracts.Http.Governance;
using Core.Modules.UserAccess.Domain.Contracts.Providers;
using Core.Modules.UserAccess.Domain.Entities;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Modules.UserAccess.Application.UseCases.Http.Governance;

/// <summary>
/// Wolverine handlers for administrative account, role, and activation governance.
/// </summary>
public sealed class UserAccessGovernanceHandlers
{
    public static Task<IReadOnlyList<UserAccountSummaryResponse>> Handle(
        ListUserAccountsQuery query,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
        HandleCore(query, services.GetRequiredService<IUserAccessContext>(), cancellationToken);

    public static Task<UserAccountSummaryResponse?> Handle(
        UpdateAccountRoleCommand command,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
        HandleCore(
            command,
            services.GetRequiredService<IUserAccessContext>(),
            cancellationToken,
            services.GetService<IIdentityProviderAdminGateway>());

    public static Task<UserAccountSummaryResponse?> Handle(
        SetAccountActiveCommand command,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
        HandleCore(
            command,
            services.GetRequiredService<IUserAccessContext>(),
            cancellationToken,
            services.GetService<IIdentityProviderAdminGateway>());

    public static Task<UserAccountSummaryResponse?> Handle(
        SetCollaboratorActiveByModuleIdCommand command,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
        HandleCore(command, services.GetRequiredService<IUserAccessContext>(), cancellationToken);

    public static Task<UserAccountSummaryResponse?> Handle(
        UpdateCollaboratorAccessByModuleIdCommand command,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
        HandleCore(command, services.GetRequiredService<IUserAccessContext>(), cancellationToken);

    internal static async Task<IReadOnlyList<UserAccountSummaryResponse>> HandleCore(
        ListUserAccountsQuery query,
        IUserAccessContext context,
        CancellationToken cancellationToken)
    {
        var includeStaff = string.IsNullOrWhiteSpace(query.AccountType)
            || string.Equals(query.AccountType, "All", StringComparison.OrdinalIgnoreCase)
            || string.Equals(query.AccountType, "Staff", StringComparison.OrdinalIgnoreCase);

        var includeClients = string.IsNullOrWhiteSpace(query.AccountType)
            || string.Equals(query.AccountType, "All", StringComparison.OrdinalIgnoreCase)
            || string.Equals(query.AccountType, "Client", StringComparison.OrdinalIgnoreCase);

        var results = new List<UserAccountSummaryResponse>();
        var search = query.SearchTerm?.Trim();

        if (includeStaff)
        {
            var staffQuery = context.Collaborators.AsNoTracking();
            if (query.ActiveOnly == true)
                staffQuery = staffQuery.Where(c => !c.Deleted);
            else if (query.ActiveOnly == false)
                staffQuery = staffQuery.Where(c => c.Deleted);

            if (!string.IsNullOrWhiteSpace(search))
                staffQuery = staffQuery.Where(c => c.Email.Contains(search));

            var staff = await staffQuery.OrderBy(c => c.Email).ToListAsync(cancellationToken);
            results.AddRange(staff.Select(MapStaff));
        }

        if (includeClients)
        {
            var clientQuery = context.Clients.AsNoTracking();
            if (query.ActiveOnly == true)
                clientQuery = clientQuery.Where(c => !c.Deleted);
            else if (query.ActiveOnly == false)
                clientQuery = clientQuery.Where(c => c.Deleted);

            if (!string.IsNullOrWhiteSpace(search))
                clientQuery = clientQuery.Where(c => c.Email.Contains(search));

            var clients = await clientQuery.OrderBy(c => c.Email).ToListAsync(cancellationToken);
            results.AddRange(clients.Select(MapClient));
        }

        return results.OrderBy(r => r.Email, StringComparer.OrdinalIgnoreCase).ToList();
    }

    internal static async Task<UserAccountSummaryResponse?> HandleCore(
        UpdateAccountRoleCommand command,
        IUserAccessContext context,
        CancellationToken cancellationToken,
        IIdentityProviderAdminGateway? identityGateway = null)
    {
        if (!string.IsNullOrWhiteSpace(command.Role) && !BuiltInRoles.IsKnown(command.Role.Trim()))
            throw new ArgumentException($"Unknown role '{command.Role}'.", nameof(command));

        var collaborator = await context.Collaborators
            .FirstOrDefaultAsync(c => c.Id == command.AccountId, cancellationToken);

        if (collaborator is null)
            return null;

        collaborator.AssignRole(command.Role);
        if (command.Sectors is not null)
            collaborator.SetSectors(command.Sectors);

        await context.SaveChangesAsync(cancellationToken);
        if (identityGateway is not null)
            await identityGateway.SyncUserRoleAsync(collaborator.Email, collaborator.Role, cancellationToken);
        return MapStaff(collaborator);
    }

    internal static async Task<UserAccountSummaryResponse?> HandleCore(
        SetAccountActiveCommand command,
        IUserAccessContext context,
        CancellationToken cancellationToken,
        IIdentityProviderAdminGateway? identityGateway = null)
    {
        var collaborator = await context.Collaborators
            .FirstOrDefaultAsync(c => c.Id == command.AccountId, cancellationToken);

        if (collaborator is not null)
        {
            if (command.Active) collaborator.Activate();
            else collaborator.Deactivate();
            await context.SaveChangesAsync(cancellationToken);
            if (identityGateway is not null)
                await identityGateway.SyncUserStatusAsync(collaborator.Email, command.Active, cancellationToken);
            return MapStaff(collaborator);
        }

        var client = await context.Clients
            .FirstOrDefaultAsync(c => c.Id == command.AccountId, cancellationToken);

        if (client is not null)
        {
            if (command.Active) client.Activate();
            else client.Deactivate();
            await context.SaveChangesAsync(cancellationToken);
            if (identityGateway is not null)
                await identityGateway.SyncUserStatusAsync(client.Email, command.Active, cancellationToken);
            return MapClient(client);
        }

        return null;
    }

    internal static async Task<UserAccountSummaryResponse?> HandleCore(
        SetCollaboratorActiveByModuleIdCommand command,
        IUserAccessContext context,
        CancellationToken cancellationToken)
    {
        var collaborator = await context.Collaborators
            .FirstOrDefaultAsync(c => c.CollaboratorModuleId == command.CollaboratorModuleId, cancellationToken);

        if (collaborator is null)
            return null;

        if (command.Active) collaborator.Activate();
        else collaborator.Deactivate();

        await context.SaveChangesAsync(cancellationToken);
        return MapStaff(collaborator);
    }

    internal static async Task<UserAccountSummaryResponse?> HandleCore(
        UpdateCollaboratorAccessByModuleIdCommand command,
        IUserAccessContext context,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(command.Role) && !BuiltInRoles.IsKnown(command.Role.Trim()))
            throw new ArgumentException($"Unknown role '{command.Role}'.", nameof(command));

        var collaborator = await context.Collaborators
            .FirstOrDefaultAsync(c => c.CollaboratorModuleId == command.CollaboratorModuleId, cancellationToken);

        if (collaborator is null)
            return null;

        collaborator.AssignRole(command.Role);
        if (command.Sectors is not null)
            collaborator.SetSectors(command.Sectors);

        await context.SaveChangesAsync(cancellationToken);
        return MapStaff(collaborator);
    }

    private static UserAccountSummaryResponse MapStaff(Collaborator collaborator) => new(
        Id: collaborator.Id,
        AccountType: "Staff",
        Email: collaborator.Email,
        Role: collaborator.Role ?? (collaborator.IsAdmin ? BuiltInRoles.Administrator : BuiltInRoles.Staff),
        Sectors: collaborator.Sectors.AsReadOnly(),
        IsAdmin: collaborator.IsAdmin,
        Active: !collaborator.Deleted,
        CreatedAt: collaborator.CreatedAt,
        LastLogin: collaborator.LastLogin,
        LinkedModuleId: collaborator.CollaboratorModuleId);

    private static UserAccountSummaryResponse MapClient(Client client) => new(
        Id: client.Id,
        AccountType: "Client",
        Email: client.Email,
        Role: BuiltInRoles.Customer,
        Sectors: Array.Empty<Core.Modules.Shared.Domain.BusinessHierarchy.ECollaboratorSector>(),
        IsAdmin: false,
        Active: !client.Deleted,
        CreatedAt: client.CreatedAt,
        LastLogin: client.LastLogin,
        LinkedModuleId: client.ClientModuleId);
}
