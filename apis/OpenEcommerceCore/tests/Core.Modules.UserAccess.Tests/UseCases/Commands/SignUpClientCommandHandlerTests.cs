using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.UserAccess.Events.Clients;
using Core.Modules.UserAccess.Application.Http.Commands.Clients.SignUpClient;
using Core.Modules.UserAccess.Application.Services;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.SignUpClient;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Core.Modules.UserAccess.Domain.Entities;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.UserAccess.Tests.UseCases.Commands;

public class SignUpClientCommandHandlerTests
{
    private readonly IUserAccessContext _dbContext;
    private readonly ISecurityService _securityService;
    private readonly IMessageBus _bus;
    private readonly ISignUpClientCommandHandler _handler;

    public SignUpClientCommandHandlerTests()
    {
        var appConfigService = Substitute.For<IAppConfigService>();
        appConfigService.GetEnvironmentVariable("user_access::DERIVATION_SECURITY_KEY")
            .Returns("default-derivation-secret-key-32chars!");

        _securityService = new SecurityService(appConfigService);
        _dbContext = Substitute.For<IUserAccessContext>();
        _bus = Substitute.For<IMessageBus>();
        _handler = new SignUpClientCommandHandler(_dbContext, _securityService, _bus);
    }

    [Fact]
    public async Task ShouldSignUpClientSuccessfully()
    {
        // Arrange
        var clients = new List<Client>().BuildMockDbSet();
        _dbContext.Clients.Returns(clients);

        var command = new SignUpClientCommand(
            "customer@example.com",
            "SecurePass123!",
            "SecurePass123!",
            "John",
            "Doe");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsValid.ShouldBeTrue();
        result.Code.ShouldBe(HttpStatusCode.Created);
        result.Result.ShouldNotBeNull();
        result.Result.Email.ShouldBe("customer@example.com");
        result.Result.Id.ShouldNotBe(Guid.Empty);
        result.Result.ClientModuleId.ShouldNotBe(Guid.Empty);

        _dbContext.Clients.Received(1).Add(Arg.Is<Client>(c => c.Email == "customer@example.com"));
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Is<ClientCreatedIntegrationEvent>(e => e.Email == "customer@example.com"));
    }

    [Fact]
    public async Task ShouldReturnConflictWhenClientAlreadyExists()
    {
        // Arrange
        var existingClient = Client.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "existing@example.com",
            new byte[] { 1, 2, 3 },
            new byte[] { 4, 5, 6 });

        var clients = new List<Client> { existingClient }.BuildMockDbSet();
        _dbContext.Clients.Returns(clients);

        var command = new SignUpClientCommand(
            "existing@example.com",
            "SecurePass123!",
            "SecurePass123!");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Code.ShouldBe(HttpStatusCode.Conflict);
        _dbContext.Clients.DidNotReceive().Add(Arg.Any<Client>());
        await _bus.DidNotReceive().PublishAsync(Arg.Any<ClientCreatedIntegrationEvent>());
    }

    [Fact]
    public void ValidatorShouldFailWhenPasswordsDoNotMatch()
    {
        // Arrange
        var validator = new SignUpClientCommandValidator();
        var command = new SignUpClientCommand(
            "test@example.com",
            "Password123!",
            "DifferentPassword123!");

        // Act
        var validation = validator.Validate(command);

        // Assert
        validation.IsValid.ShouldBeFalse();
        validation.Errors.ShouldContain(e => e.PropertyName == "ConfirmPassword");
    }
}
