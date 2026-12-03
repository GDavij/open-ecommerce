using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.HumanResources.Application.Http.Commands.Contracts.AddContracts;
using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Contracts.DynamicData.Resolvers;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.AddContracts;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.SharedSchemas;
using Core.Modules.HumanResources.Domain.Contracts.Services;
using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;
using Core.Modules.HumanResources.Domain.Exceptions.Contracts;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.Contracts.Services;
using Wolverine;
using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.HumanResources.Tests.UseCases.Contracts;

public class AddContractsCommandHandlerTests
{
    private readonly ICurrentCollaboratorAsyncResolver _currentCollaboratorResolver;
    private readonly ICollaboratorAccessBridge _collaboratorAccessBridge;
    private readonly IHumanResourcesContext _dbContext;
    private readonly IAppConfigService _configService;
    private readonly IMessageBus _bus;
    private readonly AddContractsCommandHandler _handler;

    public AddContractsCommandHandlerTests()
    {
        _currentCollaboratorResolver = Substitute.For<ICurrentCollaboratorAsyncResolver>();
        _collaboratorAccessBridge = Substitute.For<ICollaboratorAccessBridge>();
        _dbContext = Substitute.For<IHumanResourcesContext>();
        _configService = Substitute.For<IAppConfigService>();
        _bus = Substitute.For<IMessageBus>();

        _handler = new AddContractsCommandHandler(
            _currentCollaboratorResolver,
            _collaboratorAccessBridge,
            _dbContext,
            _configService,
            _bus);
    }

    [Fact]
    public async Task ShouldThrowInvalidCollaboratorException_WhenCollaboratorNotFound()
    {
        // Arrange
        _collaboratorAccessBridge.GetDeletedCollaboratorIdsAsync(Arg.Any<CancellationToken>())
            .Returns(new HashSet<Guid>());

        var emptyCollaborators = new List<Collaborator>().AsQueryable().BuildMockDbSet();
        _dbContext.Collaborators.Returns(emptyCollaborators);

        var command = new AddContractsCommand
        {
            CollaboratorId = Guid.NewGuid(),
            Contracts = new List<ContractRequestSchema>()
        };

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await Should.ThrowAsync<InvalidCollaboratorException>(act);
    }

    [Fact]
    public async Task ShouldThrowCollaboratorCannotUpdateItsContractsItSelfException_WhenSelfUpdating()
    {
        // Arrange
        var collaboratorId = Guid.NewGuid();
        var collaborator = Collaborator.Persisted(collaboratorId, "John", "john@example.com");

        _collaboratorAccessBridge.GetDeletedCollaboratorIdsAsync(Arg.Any<CancellationToken>())
            .Returns(new HashSet<Guid>());

        var collaborators = new List<Collaborator> { collaborator }.AsQueryable().BuildMockDbSet();
        _dbContext.Collaborators.Returns(collaborators);

        _currentCollaboratorResolver.ResolveAsync().Returns(collaborator);

        var command = new AddContractsCommand
        {
            CollaboratorId = collaboratorId,
            Contracts = new List<ContractRequestSchema>()
        };

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await Should.ThrowAsync<CollaboratorCannotUpdateItsContractsItSelfException>(act);
    }

    [Fact]
    public async Task ShouldThrowCollaboratorAlreadyHaveContractForSectorException_WhenActiveContractExistsForSector()
    {
        // Arrange
        var targetCollaboratorId = Guid.NewGuid();
        var currentCollaboratorId = Guid.NewGuid();

        var existingContract = Contract.Persisted(
            Guid.NewGuid(),
            ECollaboratorSector.Stock,
            DateTime.UtcNow.AddMonths(-1),
            DateTime.UtcNow.AddYears(1));

        var targetCollaborator = Collaborator.Persisted(
            targetCollaboratorId,
            "Alice",
            "alice@example.com",
            new List<Contract> { existingContract });

        var currentCollaborator = Collaborator.Persisted(
            currentCollaboratorId,
            "Admin",
            "admin@example.com");

        _collaboratorAccessBridge.GetDeletedCollaboratorIdsAsync(Arg.Any<CancellationToken>())
            .Returns(new HashSet<Guid>());

        _collaboratorAccessBridge.IsAdminAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var collaborators = new List<Collaborator> { targetCollaborator, currentCollaborator }.AsQueryable().BuildMockDbSet();
        _dbContext.Collaborators.Returns(collaborators);

        _currentCollaboratorResolver.ResolveAsync().Returns(currentCollaborator);

        var command = new AddContractsCommand
        {
            CollaboratorId = targetCollaboratorId,
            Contracts = new List<ContractRequestSchema>
            {
                new ContractRequestSchema
                {
                    Sector = ECollaboratorSector.Stock,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddYears(1),
                    ContributionsYears = new List<ContractRequestSchema.ContributionYears>()
                }
            }
        };

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await Should.ThrowAsync<CollaboratorAlreadyHaveContractForSectorException>(act);
    }
}
