using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.UserAccess.Application.UseCases.Http.Governance;
using Core.Modules.UserAccess.Domain.Contracts.Http.Governance;
using Core.Modules.UserAccess.Domain.Entities;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.UserAccess.Tests.UseCases.Governance;

public class UserAccessGovernanceTests
{
    [Fact]
    public async Task ListAccounts_ShouldReturnStaffAndClients_WithFilters()
    {
        var staffId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var staff = Collaborator.Create(staffId, Guid.NewGuid(), "staff@example.com", new byte[] { 1 }, new byte[] { 2 }, false, new List<ECollaboratorSector> { ECollaboratorSector.Stock }, BuiltInRoles.StockManager);
        var client = Client.Create(clientId, Guid.NewGuid(), "buyer@example.com", new byte[] { 1 }, new byte[] { 2 });
        client.Deactivate();

        var context = Substitute.For<IUserAccessContext>();
        var staffSet = new List<Collaborator> { staff }.BuildMockDbSet();
        var clientSet = new List<Client> { client }.BuildMockDbSet();
        context.Collaborators.Returns(staffSet);
        context.Clients.Returns(clientSet);

        var all = await UserAccessGovernanceHandlers.HandleCore(new ListUserAccountsQuery(), context, CancellationToken.None);
        all.Count.ShouldBe(2);

        var activeOnly = await UserAccessGovernanceHandlers.HandleCore(new ListUserAccountsQuery(ActiveOnly: true), context, CancellationToken.None);
        activeOnly.Count.ShouldBe(1);
        activeOnly[0].Id.ShouldBe(staffId);
        activeOnly[0].Role.ShouldBe(BuiltInRoles.StockManager);
    }

    [Fact]
    public async Task UpdateAccountRole_ShouldAssignKnownRole_AndRejectUnknownRole()
    {
        var staffId = Guid.NewGuid();
        var staff = Collaborator.Create(staffId, Guid.NewGuid(), "driver@example.com", new byte[] { 1 }, new byte[] { 2 }, false, new List<ECollaboratorSector>(), BuiltInRoles.Staff);

        var context = Substitute.For<IUserAccessContext>();
        var staffSet = new List<Collaborator> { staff }.BuildMockDbSet();
        context.Collaborators.Returns(staffSet);

        var updated = await UserAccessGovernanceHandlers.HandleCore(
            new UpdateAccountRoleCommand(staffId, BuiltInRoles.Driver, new List<ECollaboratorSector> { ECollaboratorSector.HumanResources }),
            context,
            CancellationToken.None);

        updated.ShouldNotBeNull();
        updated.Role.ShouldBe(BuiltInRoles.Driver);
        updated.Sectors.ShouldBe(new[] { ECollaboratorSector.HumanResources });
        await context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());

        await Should.ThrowAsync<ArgumentException>(() =>
            UserAccessGovernanceHandlers.HandleCore(new UpdateAccountRoleCommand(staffId, "SuperHacker", null), context, CancellationToken.None));
    }

    [Fact]
    public async Task SetAccountActive_ShouldToggleCollaboratorAndClientActivation()
    {
        var staffId = Guid.NewGuid();
        var moduleId = Guid.NewGuid();
        var staff = Collaborator.Create(staffId, moduleId, "ops@example.com", new byte[] { 1 }, new byte[] { 2 }, false, new List<ECollaboratorSector>(), BuiltInRoles.LogisticsManager);

        var context = Substitute.For<IUserAccessContext>();
        var staffSet = new List<Collaborator> { staff }.BuildMockDbSet();
        var clientSet = new List<Client>().BuildMockDbSet();
        context.Collaborators.Returns(staffSet);
        context.Clients.Returns(clientSet);

        var deactivated = await UserAccessGovernanceHandlers.HandleCore(new SetAccountActiveCommand(staffId, false), context, CancellationToken.None);
        deactivated.ShouldNotBeNull();
        deactivated.Active.ShouldBeFalse();

        var reactivated = await UserAccessGovernanceHandlers.HandleCore(new SetCollaboratorActiveByModuleIdCommand(moduleId, true), context, CancellationToken.None);
        reactivated.ShouldNotBeNull();
        reactivated.Active.ShouldBeTrue();
    }
}
