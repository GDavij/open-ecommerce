using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.UserAccess.Application.Http.Commands.Collaborators.CreateCollaboratorSession;
using Core.Modules.UserAccess.Application.Services;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Collaborators.CreateCollaboratorSession;
using Core.Modules.UserAccess.Domain.Contracts.Providers;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Core.Modules.UserAccess.Domain.Entities;
using Core.Modules.UserAccess.Domain.Helpers;
using Core.Modules.UserAccess.Domain.Models;
using Shouldly;
using MockQueryable.NSubstitute;
using NSubstitute;
using Xunit;

namespace Core.Modules.UserAccess.Tests.UseCases.Commands;

public class CreateCollaboratorSessionCommandHandlerTests
{
    private readonly IAppConfigService _appConfigService;
    private readonly ISecurityService _securityService;
    private readonly IUserAccessContext _dbContext;
    private readonly ICreateCollaboratorSessionCommandHandler _command;
    private readonly IUserAccessDateTimeProvider _userAccessDateTimeProvider;
    
    public CreateCollaboratorSessionCommandHandlerTests()
    {
        _appConfigService = Substitute.For<IAppConfigService>();
        _securityService = new SecurityService(_appConfigService);
        _dbContext = Substitute.For<IUserAccessContext>();
        _userAccessDateTimeProvider = Substitute.For<IUserAccessDateTimeProvider>();
        _command = new CreateCollaboratorSessionCommandHandler(_dbContext, _securityService, _userAccessDateTimeProvider);
    }

    [Fact]
    internal async Task ShouldCreateCollaboratorSession()
    {
        // Arrange
        CancellationToken cancellationToken = default;
        
        // Mock AppSettings Variables
        string systemSecurityKeyEnvironmentVariableName = "user_access::DERIVATION_SECURITY_KEY";
        
        _appConfigService.GetEnvironmentVariable(systemSecurityKeyEnvironmentVariableName)
            .Returns("unit-tests-system-security-key");

        string systemValidationKeyEnvironmentVariableName = "user_access::JWT_SECURITY_KEY";
        
        _appConfigService.GetEnvironmentVariable(systemValidationKeyEnvironmentVariableName)
            .Returns("unit-tests-jwt-security-key");
        
        string collaboratorEmail = "dev@unittests.com";
        string rawCollaboratorPassword = "secure-unit-test-password";

        byte[] collaboratorSecurityKey = _securityService.GenerateSecurityKey();
        byte[] derivedCollaboratorPassword = await _securityService.DerivePassword(
            rawCollaboratorPassword,
            collaboratorSecurityKey,
            cancellationToken);

        Collaborator mockedDatabaseCollaborator = Collaborator.Create(
            Guid.NewGuid(),
            default,
            collaboratorEmail,
            derivedCollaboratorPassword,
            collaboratorSecurityKey,
            false,
            new List<ECollaboratorSector> { ECollaboratorSector.Stock });

        CreateCollaboratorSessionCommand request = new CreateCollaboratorSessionCommand(collaboratorEmail, rawCollaboratorPassword);
        
        // Mock Database Return 
        IQueryable<Collaborator> mockCollaboratorQueryable = new List<Collaborator>
        {
            mockedDatabaseCollaborator
        }.AsQueryable();

        var mockCollaboratorDbSet = mockCollaboratorQueryable.BuildMockDbSet();
        _dbContext.Collaborators.Returns(mockCollaboratorDbSet);
        
        
        // Mock DateTime for Token Equality
        DateTimeOffset testEnvironmentDateTimeOffset = DateTimeOffset.UtcNow;
        _userAccessDateTimeProvider.UtcNowOffset.Returns(testEnvironmentDateTimeOffset);
        
        // Act
        var result = await _command.Handle(request, cancellationToken);

        // Assert
        Token expectedToken = Token.Create(
            mockedDatabaseCollaborator.Id,
            mockedDatabaseCollaborator.Password,
            ETokenType.Collaborator,
            TokenExpirationTimeScope.OneDayFromNow(_userAccessDateTimeProvider));

        string expectedEncodedToken = _securityService.EncodeToken(expectedToken);

        result.IsValid
            .ShouldBeTrue();

        result.Code
            .ShouldBe(HttpStatusCode.OK);

        result.Result!.Token
            .ShouldBe(expectedEncodedToken);
    }

    [Fact]
    internal async Task ShouldNotCreateCollaboratorSessionForDeletedCollaborator()
    {
        // Arrange
        CancellationToken cancellationToken = default;

        // Mock AppSettings Variables
        string systemSecurityKeyEnvironmentVariableName = "user_access::DERIVATION_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(systemSecurityKeyEnvironmentVariableName)
            .Returns("unit-tests-system-security-key");

        string systemValidationKeyEnvironmentVariableName = "user_access::JWT_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(systemValidationKeyEnvironmentVariableName)
            .Returns("unit-tests-jwt-security-key");

        string collaboratorEmail = "dev@unittests.com";
        string rawCollaboratorPassword = "secure-unit-test-password";

        byte[] collaboratorSecurityKey = _securityService.GenerateSecurityKey();
        byte[] derivedCollaboratorPassword = await _securityService.DerivePassword(
            rawCollaboratorPassword,
            collaboratorSecurityKey,
            cancellationToken);

        Collaborator mockedDatabaseCollaborator = CreateDeletedCollaborator(
            Guid.NewGuid(),
            default,
            collaboratorEmail,
            derivedCollaboratorPassword,
            collaboratorSecurityKey,
            ECollaboratorSector.Stock);

        CreateCollaboratorSessionCommand request = new CreateCollaboratorSessionCommand(collaboratorEmail, rawCollaboratorPassword);

        // Mock Database Return 
        IQueryable<Collaborator> mockCollaboratorQueryable = new List<Collaborator>
        {
            mockedDatabaseCollaborator
        }.AsQueryable();

        var mockCollaboratorDbSet = mockCollaboratorQueryable.BuildMockDbSet();
        _dbContext.Collaborators.Returns(mockCollaboratorDbSet);


        // Mock DateTime for Token Equality
        DateTimeOffset testEnvironmentDateTimeOffset = DateTimeOffset.UtcNow;
        _userAccessDateTimeProvider.UtcNowOffset.Returns(testEnvironmentDateTimeOffset);

        // Act
        var result = await _command.Handle(request, cancellationToken);

        // Assert
        result.IsValid
            .ShouldBeFalse();

        result.Code
            .ShouldBe(HttpStatusCode.NotFound);

        result.Result
            .ShouldBeNull();
    }
    
    [Fact]
    internal async Task ShouldNotCreateCollaboratorSessionWithNotExistentEmail()
    {
        // Arrange
        CancellationToken cancellationToken = default;

        // Mock AppSettings Variables
        string systemSecurityKeyEnvironmentVariableName = "user_access::DERIVATION_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(systemSecurityKeyEnvironmentVariableName)
            .Returns("unit-tests-system-security-key");

        string systemValidationKeyEnvironmentVariableName = "user_access::JWT_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(systemValidationKeyEnvironmentVariableName)
            .Returns("unit-tests-jwt-security-key");

        string collaboratorEmail = "dev@unittests.com";
        string rawCollaboratorPassword = "secure-unit-test-password";

        byte[] collaboratorSecurityKey = _securityService.GenerateSecurityKey();
        byte[] derivedCollaboratorPassword = await _securityService.DerivePassword(
            rawCollaboratorPassword,
            collaboratorSecurityKey,
            cancellationToken);

        Collaborator mockedDatabaseCollaborator = Collaborator.Create(
            Guid.NewGuid(),
            default,
            collaboratorEmail,
            derivedCollaboratorPassword,
            collaboratorSecurityKey,
            false,
            new List<ECollaboratorSector> { ECollaboratorSector.Stock });

        string collaboratorWrongEmail = "dev@unittests.com.br";
        CreateCollaboratorSessionCommand request = new CreateCollaboratorSessionCommand(collaboratorWrongEmail, rawCollaboratorPassword);

        // Mock Database Return 
        IQueryable<Collaborator> mockCollaboratorQueryable = new List<Collaborator>
        {
            mockedDatabaseCollaborator
        }.AsQueryable();

        var mockCollaboratorDbSet = mockCollaboratorQueryable.BuildMockDbSet();
        _dbContext.Collaborators.Returns(mockCollaboratorDbSet);


        // Mock DateTime for Token Equality
        DateTimeOffset testEnvironmentDateTimeOffset = DateTimeOffset.UtcNow;
        _userAccessDateTimeProvider.UtcNowOffset.Returns(testEnvironmentDateTimeOffset);

        // Act
        var result = await _command.Handle(request, cancellationToken);

        // Assert
        result.IsValid
            .ShouldBeFalse();

        result.Code
            .ShouldBe(HttpStatusCode.NotFound);

        result.Result
            .ShouldBeNull();
    }
    
    [Fact]
    internal async Task ShouldNotCreateCollaboratorSessionWithWrongPassword()
    {
        // Arrange
        CancellationToken cancellationToken = default;

        // Mock AppSettings Variables
        string systemSecurityKeyEnvironmentVariableName = "user_access::DERIVATION_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(systemSecurityKeyEnvironmentVariableName)
            .Returns("unit-tests-system-security-key");

        string systemValidationKeyEnvironmentVariableName = "user_access::JWT_SECURITY_KEY";

        _appConfigService.GetEnvironmentVariable(systemValidationKeyEnvironmentVariableName)
            .Returns("unit-tests-jwt-security-key");

        string collaboratorEmail = "dev@unittests.com";
        string rawCollaboratorPassword = "secure-unit-test-password";

        byte[] collaboratorSecurityKey = _securityService.GenerateSecurityKey();
        byte[] derivedCollaboratorPassword = await _securityService.DerivePassword(
            rawCollaboratorPassword,
            collaboratorSecurityKey,
            cancellationToken);

        Collaborator mockedDatabaseCollaborator = Collaborator.Create(
            Guid.NewGuid(),
            default,
            collaboratorEmail,
            derivedCollaboratorPassword,
            collaboratorSecurityKey,
            false,
            new List<ECollaboratorSector> { ECollaboratorSector.Stock });

        string collaboratorWrongRawPassword = "secure-unit-test-wrong-password";
        CreateCollaboratorSessionCommand request = new CreateCollaboratorSessionCommand(collaboratorEmail, collaboratorWrongRawPassword);

        // Mock Database Return 
        IQueryable<Collaborator> mockCollaboratorQueryable = new List<Collaborator>
        {
            mockedDatabaseCollaborator
        }.AsQueryable();

        var mockCollaboratorDbSet = mockCollaboratorQueryable.BuildMockDbSet();
        _dbContext.Collaborators.Returns(mockCollaboratorDbSet);


        // Mock DateTime for Token Equality
        DateTimeOffset testEnvironmentDateTimeOffset = DateTimeOffset.UtcNow;
        _userAccessDateTimeProvider.UtcNowOffset.Returns(testEnvironmentDateTimeOffset);

        // Act
        var result = await _command.Handle(request, cancellationToken);

        // Assert
        result.IsValid
            .ShouldBeFalse();

        result.Code
            .ShouldBe(HttpStatusCode.BadRequest);

        result.Result
            .ShouldBeNull();
    }

    private Collaborator CreateDeletedCollaborator(
        Guid id,
        Guid moduleCollaboratorId,
        string email,
        byte[] password,
        byte[] securityKey,
        ECollaboratorSector sector)
    {
        var collaborator = Collaborator.Create(
            id,
            moduleCollaboratorId,
            email,
            password,
            securityKey,
            false,
            new List<ECollaboratorSector> { sector });

        collaborator.Delete();
        return collaborator;
    }
}