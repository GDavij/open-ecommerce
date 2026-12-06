using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.HumanResources.Application.Http.Commands.Contracts.BreakContract;
using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Contracts.DynamicData.Resolvers;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.BreakContract;
using Core.Modules.HumanResources.Domain.Contracts.Services;
using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.HumanResources.Domain.Exceptions.Contracts;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Wolverine;
using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.HumanResources.Tests.UseCases.Contracts;

public class BreakContractCommandHandlerTests
{
    private readonly IHumanResourcesContext _dbContext;
    private readonly ICurrentCollaboratorAsyncResolver _currentCollaboratorResolver;
    private readonly ICollaboratorAccessBridge _collaboratorAccessBridge;
    private readonly IMessageBus _bus;
    private readonly BreakContractCommandHandler _handler;

    public BreakContractCommandHandlerTests()
    {
        _dbContext = Substitute.For<IHumanResourcesContext>();
        _currentCollaboratorResolver = Substitute.For<ICurrentCollaboratorAsyncResolver>();
        _collaboratorAccessBridge = Substitute.For<ICollaboratorAccessBridge>();
        _bus = Substitute.For<IMessageBus>();

        _handler = new BreakContractCommandHandler(
            _dbContext,
            _currentCollaboratorResolver,
            _collaboratorAccessBridge,
            _bus);
    }

    [Fact]
    public async Task ShouldThrowInvalidContractException_WhenContractDoesNotExist()
    {
        // Arrange
        var emptyContracts = new List<Contract>().AsQueryable().BuildMockDbSet();
        _dbContext.Contracts.Returns(emptyContracts);

        var command = new BreakContractCommand(Guid.NewGuid());

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await Should.ThrowAsync<InvalidContractException>(act);
    }

    [Fact]
    public async Task ShouldThrowCannotBreakUniqueContractException_WhenCollaboratorHasOnlyOneActiveContract()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var collaboratorId = Guid.NewGuid();

        var collaborator = Collaborator.Persisted(collaboratorId, "Bob", "bob@example.com");

        var contract = Contract.Persisted(
            contractId,
            ECollaboratorSector.Stock,
            DateTime.UtcNow.AddMonths(-6),
            DateTime.UtcNow.AddYears(1),
            collaborator: collaborator);

        collaborator.Contracts.Add(contract);

        var contracts = new List<Contract> { contract }.AsQueryable().BuildMockDbSet();
        _dbContext.Contracts.Returns(contracts);

        var command = new BreakContractCommand(contractId);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await Should.ThrowAsync<CannotBreakUniqueContractException>(act);
    }
}
