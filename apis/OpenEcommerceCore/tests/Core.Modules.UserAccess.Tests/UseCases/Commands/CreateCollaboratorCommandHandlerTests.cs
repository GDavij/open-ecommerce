using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Dtos;
using Core.Modules.UserAccess.Application.Messaging.Commands.Collaborators;
using Core.Modules.UserAccess.Application.Services;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Core.Modules.UserAccess.Domain.Entities;
using Shouldly;
using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using Xunit;

namespace Core.Modules.UserAccess.Tests.UseCases.Commands;

public class CreateCollaboratorCommandHandlerTests
{
    private readonly IAppConfigService _appConfigService;
    private readonly ISecurityService _securityService;
    private readonly IUserAccessContext _dbContext;
    private readonly ICreateCollaboratorCommandHandler _command;

    public CreateCollaboratorCommandHandlerTests()
    {
        _appConfigService = Substitute.For<IAppConfigService>();
        _securityService = new SecurityService(_appConfigService);
        _dbContext = Substitute.For<IUserAccessContext>();
        _command = new CreateCollaboratorCommandHandler(_dbContext, _securityService);
    }
    
    [Fact]
    internal async Task ShouldCreateCollaboratorIntoDatabase()
    {
        // Arrange
        string systemSecurityKeyEnvironmentVariableName = "user_access::DERIVATION_SECURITY_KEY";
        
        _appConfigService.GetEnvironmentVariable(systemSecurityKeyEnvironmentVariableName)
            .Returns("unit-tests-system-security-key");
        
        string secretValidationKeyEnvironmentVariableName = "user_access::JWT_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(secretValidationKeyEnvironmentVariableName)
            .Returns("unit-tests-jwt-security-key");

        IQueryable<Collaborator> collaboratorQueryable = new List<Collaborator>().AsQueryable();
        DbSet<Collaborator> mockedCollaboratorDbSet = collaboratorQueryable.BuildMockDbSet();

        _dbContext.Collaborators
            .Returns(mockedCollaboratorDbSet);

        var collaboratorCreatedDto = new CollaboratorCreatedDto
        {
            Id = Guid.NewGuid(),
            FirstName = "Test",
            LastName = "Collaborator",
            Email = "unittestcollaborator@email.com",
            Password = "secret-unit-test-password",
            Sectors = new List<ECollaboratorSector> { ECollaboratorSector.Stock },
            IsAdmin = false
        };

        var integrationEvent = CreatedCollaboratorIntegrationEvent.CreateEvent(collaboratorCreatedDto);

        Collaborator? createdCollaborator = null;
        _dbContext.Collaborators.Add(Arg.Do<Collaborator>(c => createdCollaborator = c));
        
        // Act
        await _command.Handle(integrationEvent, CancellationToken.None);
        
        // Assert
        createdCollaborator
            .ShouldNotBeNull();

        createdCollaborator!.CollaboratorModuleId
            .ShouldBe(collaboratorCreatedDto.Id);

        createdCollaborator.Email
            .ShouldBe(collaboratorCreatedDto.Email);

        createdCollaborator.Sectors
            .ShouldContain(ECollaboratorSector.Stock);

        createdCollaborator.IsAdmin
            .ShouldBeFalse();
    }
}
