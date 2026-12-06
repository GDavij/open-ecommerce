using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Dtos;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.UserAccess.Application.Messaging.Commands.Collaborators;
using Core.Modules.UserAccess.Application.Services;
using Core.Modules.UserAccess.Domain.Entities;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.UserAccess.Tests.UseCases.Commands;

public class DriverRoleTests
{
    [Fact]
    public void BuiltInLocalProfile_KeepsAdministrator_AndAddsDriver()
    {
        BuiltInRoles.All.ShouldContain(BuiltInRoles.Administrator);
        BuiltInRoles.All.ShouldContain(BuiltInRoles.Driver);
        BuiltInRoles.IsKnown(BuiltInRoles.Driver).ShouldBeTrue();
        BuiltInRoles.IsKnown("Courier").ShouldBeFalse();
    }

    [Fact]
    public void ShippingDeliver_AllowsDriverAndLogistics_ButDeniesAdministrator()
    {
        DeliveryAccess.Allows(Principal(BuiltInRoles.Driver)).ShouldBeTrue();
        DeliveryAccess.Allows(Principal(BuiltInRoles.Administrator)).ShouldBeFalse();
        DeliveryAccess.Allows(Principal(BuiltInRoles.LogisticsManager)).ShouldBeTrue();
        DeliveryAccess.Allows(Principal(BuiltInRoles.Staff)).ShouldBeFalse();
        DeliveryAccess.Allows(new ClaimsPrincipal(new ClaimsIdentity())).ShouldBeFalse();
    }

    [Fact]
    public async Task CreateCollaborator_AcceptsDriverRole()
    {
        var config = Substitute.For<IAppConfigService>();
        config.GetEnvironmentVariable("user_access::DERIVATION_SECURITY_KEY")
            .Returns("unit-tests-system-security-key");
        var security = new SecurityService(config);
        var db = Substitute.For<IUserAccessContext>();
        var collaborators = new List<Collaborator>().AsQueryable().BuildMockDbSet();
        db.Collaborators.Returns(collaborators);

        Collaborator? created = null;
        db.Collaborators.Add(Arg.Do<Collaborator>(collaborator => created = collaborator));

        var handler = new CreateCollaboratorCommandHandler(db, security);
        await handler.Handle(CreatedCollaboratorIntegrationEvent.CreateEvent(new CollaboratorCreatedDto
        {
            Id = Guid.NewGuid(),
            FirstName = "Carlos",
            LastName = "Lima",
            Email = "carlos.lima@openecommerce.io",
            Password = "driver-password",
            Sectors = new List<ECollaboratorSector>(),
            IsAdmin = false,
            Role = BuiltInRoles.Driver
        }), CancellationToken.None);

        created.ShouldNotBeNull();
        created!.Role.ShouldBe(BuiltInRoles.Driver);
        created.IsAdmin.ShouldBeFalse();
    }

    private static ClaimsPrincipal Principal(string role)
    {
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, role) }, "test");
        return new ClaimsPrincipal(identity);
    }
}
