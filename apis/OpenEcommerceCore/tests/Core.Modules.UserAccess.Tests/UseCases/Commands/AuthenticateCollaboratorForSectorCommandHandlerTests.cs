using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Domain.Models;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Commands.UserAccess.Auth;
using Core.Modules.UserAccess.Application.Messaging.Commands.Auth;
using Core.Modules.UserAccess.Application.Services;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Auth;
using Core.Modules.UserAccess.Domain.Contracts.Providers;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Core.Modules.UserAccess.Domain.Entities;
using Core.Modules.UserAccess.Domain.Helpers;
using Core.Modules.UserAccess.Domain.Models;
using Shouldly;
using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using Xunit;

namespace Core.Modules.UserAccess.Tests.UseCases.Commands;

public class AuthenticateCollaboratorForSectorCommandHandlerTests
{
    private readonly IUserAccessContext _dbContext;
    private readonly ISecurityService _securityService;
    private readonly IAppConfigService _appConfigService;
    private readonly IUserAccessDateTimeProvider _userAccessDateTimeProvider;
    private readonly IAuthenticateCollaboratorForSectorCommandHandler _command;

    public AuthenticateCollaboratorForSectorCommandHandlerTests()
    {
        _dbContext = Substitute.For<IUserAccessContext>();
        _appConfigService = Substitute.For<IAppConfigService>();
        _securityService = new SecurityService(_appConfigService);
        _userAccessDateTimeProvider = Substitute.For<IUserAccessDateTimeProvider>();
        _command = new AuthenticateCollaboratorForSectorCommandHandler(_securityService, _dbContext, _userAccessDateTimeProvider);
    }
    
    [Fact]
    internal async Task ShouldAuthenticateValidCollaboratorForItsModule()
    {
        // Arrange
        CancellationToken cancellationToken = default;
        
        string systemSecurityKeyEnvironmentVariableName = "user_access::DERIVATION_SECURITY_KEY";
        
        _appConfigService.GetEnvironmentVariable(systemSecurityKeyEnvironmentVariableName)
            .Returns("unit-tests-system-security-key");
        
        string secretValidationKeyEnvironmentVariableName = "user_access::JWT_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(secretValidationKeyEnvironmentVariableName)
            .Returns("unit-tests-jwt-security-key");
        
        string rawCollaboratorPassword = "secure-unit-tests-collaborator-password";
        
        byte[] securityKey = _securityService.GenerateSecurityKey();
        byte[] derivedPassword = await _securityService.DerivePassword(
            rawCollaboratorPassword,
            securityKey,
            cancellationToken);
        
        ECollaboratorSector collaboratorSector = ECollaboratorSector.Stock;

        // Mock Database 
        var databaseCollaborator = Collaborator.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "collaboratoremail@unittests.com",
            derivedPassword,
            securityKey,
            false,
            new List<ECollaboratorSector> { collaboratorSector });

        IQueryable<Collaborator> mockCollaboratorQueryable = new List<Collaborator>
        {
            databaseCollaborator
        }.AsQueryable();

        DbSet<Collaborator> mockCollaboratorDbSet = mockCollaboratorQueryable.BuildMockDbSet();

        _dbContext.Collaborators.Returns(mockCollaboratorDbSet);
        
        // Mock DateTime for Token Equality
        DateTimeOffset testEnvironmentDateTimeOffset = DateTimeOffset.UtcNow;
        _userAccessDateTimeProvider.UtcNowOffset.Returns(testEnvironmentDateTimeOffset);
        
        var validToken = Token.Create(
            databaseCollaborator.Id,
            databaseCollaborator.Password,
            ETokenType.Collaborator,
            TokenExpirationTimeScope.OneDayFromNow(_userAccessDateTimeProvider));
        
        var validEncodedToken = _securityService.EncodeToken(validToken);

        var request = new AuthenticateCollaboratorForSectorCommand(validEncodedToken, collaboratorSector);

        // Act
        var authenticationResult = await _command.Handle(request, cancellationToken);
        
        // Assert
        authenticationResult.ShouldNotBeNull();
        authenticationResult.IsAuthenticated
            .ShouldBeTrue();

        authenticationResult.Identity!.Id
            .ShouldBe(databaseCollaborator.CollaboratorModuleId!.Value);
    }
    
    [Fact]
    internal async Task ShouldNotAuthenticateValidCollaboratorForWrongModule()
    {
        // Arrange
        CancellationToken cancellationToken = default;
        
        string systemSecurityKeyEnvironmentVariableName = "user_access::DERIVATION_SECURITY_KEY";
        
        _appConfigService.GetEnvironmentVariable(systemSecurityKeyEnvironmentVariableName)
            .Returns("unit-tests-system-security-key");
        
        string secretValidationKeyEnvironmentVariableName = "user_access::JWT_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(secretValidationKeyEnvironmentVariableName)
            .Returns("unit-tests-jwt-security-key");
        
        string rawCollaboratorPassword = "secure-unit-tests-collaborator-password";
        
        byte[] securityKey = _securityService.GenerateSecurityKey();
        byte[] derivedPassword = await _securityService.DerivePassword(
            rawCollaboratorPassword,
            securityKey,
            cancellationToken);
        
        ECollaboratorSector collaboratorSector = ECollaboratorSector.Stock;

        // Mock Database 
        var databaseCollaborator = Collaborator.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "collaboratoremail@unittests.com",
            derivedPassword,
            securityKey,
            false,
            new List<ECollaboratorSector> { ECollaboratorSector.HumanResources });

        IQueryable<Collaborator> mockCollaboratorQueryable = new List<Collaborator>
        {
            databaseCollaborator
        }.AsQueryable();

        DbSet<Collaborator> mockCollaboratorDbSet = mockCollaboratorQueryable.BuildMockDbSet();

        _dbContext.Collaborators.Returns(mockCollaboratorDbSet);
        
        // Mock DateTime for Token Equality
        DateTimeOffset testEnvironmentDateTimeOffset = DateTimeOffset.UtcNow;
        _userAccessDateTimeProvider.UtcNowOffset.Returns(testEnvironmentDateTimeOffset);
        
        var validToken = Token.Create(
            databaseCollaborator.Id,
            databaseCollaborator.Password,
            ETokenType.Collaborator,
            TokenExpirationTimeScope.OneDayFromNow(_userAccessDateTimeProvider));
        
        var validEncodedToken = _securityService.EncodeToken(validToken);

        var request = new AuthenticateCollaboratorForSectorCommand(validEncodedToken, collaboratorSector);

        // Act
        var authenticationResult = await _command.Handle(request, cancellationToken);
        
        // Assert
        authenticationResult.ShouldNotBeNull();
        authenticationResult.IsAuthenticated
            .ShouldBeFalse();
    }
    
    [Fact]
    internal async Task ShouldNotAuthenticateInvalidCollaboratorForItsModule()
    {
        // Arrange
        CancellationToken cancellationToken = default;
        
        string systemSecurityKeyEnvironmentVariableName = "user_access::DERIVATION_SECURITY_KEY";
        
        _appConfigService.GetEnvironmentVariable(systemSecurityKeyEnvironmentVariableName)
            .Returns("unit-tests-system-security-key");
        
        string secretValidationKeyEnvironmentVariableName = "user_access::JWT_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(secretValidationKeyEnvironmentVariableName)
            .Returns("unit-tests-jwt-security-key");
        
        string rawCollaboratorPassword = "secure-unit-tests-collaborator-password";
        
        byte[] securityKey = _securityService.GenerateSecurityKey();
        byte[] derivedPassword = await _securityService.DerivePassword(
            rawCollaboratorPassword,
            securityKey,
            cancellationToken);
        
        ECollaboratorSector collaboratorSector = ECollaboratorSector.Stock;

        // Mock Database 
        var databaseCollaborator = Collaborator.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "collaboratoremail@unittests.com",
            derivedPassword,
            securityKey,
            false,
            new List<ECollaboratorSector> { collaboratorSector });

        IQueryable<Collaborator> mockCollaboratorQueryable = new List<Collaborator>
        {
            databaseCollaborator
        }.AsQueryable();

        DbSet<Collaborator> mockCollaboratorDbSet = mockCollaboratorQueryable.BuildMockDbSet();

        _dbContext.Collaborators.Returns(mockCollaboratorDbSet);
        
        // Mock DateTime for Token Equality
        DateTimeOffset testEnvironmentDateTimeOffset = DateTimeOffset.UtcNow;
        _userAccessDateTimeProvider.UtcNowOffset.Returns(testEnvironmentDateTimeOffset);

        var invalidEncodedToken = "invalid-jwt";

        var request = new AuthenticateCollaboratorForSectorCommand(invalidEncodedToken, collaboratorSector);

        // Act
        var authenticationResult = await _command.Handle(request, cancellationToken);
        
        // Assert
        authenticationResult.ShouldNotBeNull();
        authenticationResult.IsAuthenticated
            .ShouldBeFalse();
    }
    
    [Fact]
    internal async Task ShouldAuthenticateValidCollaboratorForItsModuleWithNotExistentId()
    {
        // Arrange
        CancellationToken cancellationToken = default;
        
        string systemSecurityKeyEnvironmentVariableName = "user_access::DERIVATION_SECURITY_KEY";
        
        _appConfigService.GetEnvironmentVariable(systemSecurityKeyEnvironmentVariableName)
            .Returns("unit-tests-system-security-key");
        
        string secretValidationKeyEnvironmentVariableName = "user_access::JWT_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(secretValidationKeyEnvironmentVariableName)
            .Returns("unit-tests-jwt-security-key");
        
        string rawCollaboratorPassword = "secure-unit-tests-collaborator-password";
        
        byte[] securityKey = _securityService.GenerateSecurityKey();
        byte[] derivedPassword = await _securityService.DerivePassword(
            rawCollaboratorPassword,
            securityKey,
            cancellationToken);
        
        ECollaboratorSector collaboratorSector = ECollaboratorSector.Stock;

        // Mock Database 
        var databaseCollaborator = Collaborator.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "collaboratoremail@unittests.com",
            derivedPassword,
            securityKey,
            false,
            new List<ECollaboratorSector> { collaboratorSector });

        IQueryable<Collaborator> mockCollaboratorQueryable = new List<Collaborator>
        {
            databaseCollaborator
        }.AsQueryable();

        DbSet<Collaborator> mockCollaboratorDbSet = mockCollaboratorQueryable.BuildMockDbSet();

        _dbContext.Collaborators.Returns(mockCollaboratorDbSet);
        
        // Mock DateTime for Token Equality
        DateTimeOffset testEnvironmentDateTimeOffset = DateTimeOffset.UtcNow;
        _userAccessDateTimeProvider.UtcNowOffset.Returns(testEnvironmentDateTimeOffset);
        
        Guid invalidCollaboratorId = Guid.NewGuid();
        
        var token = Token.Create(
            invalidCollaboratorId,
            databaseCollaborator.Password,
            ETokenType.Collaborator,
            TokenExpirationTimeScope.OneDayFromNow(_userAccessDateTimeProvider));

        var invalidEncodedToken = _securityService.EncodeToken(token);

        var request = new AuthenticateCollaboratorForSectorCommand(invalidEncodedToken, collaboratorSector);

        // Act
        var authenticationResult = await _command.Handle(request, cancellationToken);
        
        // Assert
        authenticationResult.ShouldNotBeNull();
        authenticationResult.IsAuthenticated
            .ShouldBeFalse();
    }
}
