using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.MeasureUnit;
using Core.Modules.Stock.Application.Http.Commands.CreateMeasureUnit;
using Core.Modules.Stock.Domain.Constants;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateMeasureUnit;
using Core.Modules.Stock.Domain.Entities;
using Core.Modules.Stock.Domain.Exceptions.MeasureUnit;
using Shouldly;
using Wolverine;
using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using Xunit;

namespace Core.Modules.Stock.Tests.UseCases.Http.Commands.CreateMeasureUnit;

public class CreateMeasureUnitCommandHandlerTests
{
    private readonly string _adminDashboardBaseUrl;
    private readonly IAppConfigService _configService;
    private readonly IMessageBus _bus;
    private readonly IStockContext _dbContext;
    private readonly ICreateMeasureUnitCommandHandler _commandHandler;

    public CreateMeasureUnitCommandHandlerTests()
    {
        _adminDashboardBaseUrl = "https://localhost:8080/dashboard";

        _configService = Substitute.For<IAppConfigService>();
        _configService.GetEnvironmentVariable(StockModuleUrls.AdministrativeDashboardEnvironmentVariable)
            .Returns(_adminDashboardBaseUrl);

        _bus = Substitute.For<IMessageBus>();
        _dbContext = Substitute.For<IStockContext>();
        _commandHandler = new CreateMeasureUnitCommandHandler(_dbContext, _bus, _configService);
    }

    [Fact]
    internal async Task ShouldCreateMeasureUnitForValidCommand()
    {
        //Arrange
        DbSet<MeasureUnit> measureUnitDbSet = new List<MeasureUnit>()
            .AsQueryable()
            .BuildMockDbSet();

        _dbContext.MeasureUnits
            .Returns(measureUnitDbSet);

        MeasureUnit createdMeasureUnit = null!;

        _dbContext.MeasureUnits.Add(Arg.Do<MeasureUnit>(m => createdMeasureUnit = m));

        var command = new CreateMeasureUnitCommand
        {
            Name = "Megabyte",
            ShortName = null,
            Symbol = "MB"
        };

        //Act
        var result = await _commandHandler.Handle(command, default);

        //Assert
        result.Resource
            .ShouldBe($"{_adminDashboardBaseUrl}/measureUnits/{createdMeasureUnit.Id}");

        await _dbContext
            .Received(1)
            .SaveChangesAsync(default);

        await _bus
            .Received(1)
            .PublishAsync(Arg.Is<MeasureUnitCreatedIntegrationEvent>(ev =>
                ev.MeasureUnit.Id == createdMeasureUnit.Id &&
                ev.MeasureUnit.Name == createdMeasureUnit.Name &&
                ev.MeasureUnit.ShortName == createdMeasureUnit.ShortName
            ));
    }

    [Fact]
    internal async Task ShouldNotCreateMeasureUnitForInvalidCommandWithSameNameOrShortnameAsExistentMeasureUnit()
    {
        //Arrange - Found Existent Name
        var existentMeasureUnit = MeasureUnit.Create("Kilogram", "Kilo", "Kg");

        DbSet<MeasureUnit> measureUnitDbSet = new List<MeasureUnit>
            {
                existentMeasureUnit
            }
            .AsQueryable()
            .BuildMockDbSet();

        _dbContext.MeasureUnits
            .Returns(measureUnitDbSet);

        var command = new CreateMeasureUnitCommand
        {
            Name = existentMeasureUnit.Name,
            ShortName = "any-str-shortname",
            Symbol = "Kg"
        };

        Func<Task> action = async () => { await _commandHandler.Handle(command, default); };

        //Act
        var exception = await Should.ThrowAsync<AlreadyExistentMeasureUnitException>(action);

        //Assert 
        exception.Message
            .ShouldBe($"Found Existent Measure Unit with same Name {existentMeasureUnit.Name} or same ShortName {existentMeasureUnit.ShortName}, Conflict Exception");

        await _dbContext
            .Received(0)
            .SaveChangesAsync(default);

        await _bus
            .Received(0)
            .PublishAsync(Arg.Any<MeasureUnitCreatedIntegrationEvent>());

        //Arrange - Found Existent Shortname
        command = new CreateMeasureUnitCommand
        {
            Name = "any-str-name",
            ShortName = existentMeasureUnit.ShortName,
            Symbol = "Kg"
        };

        action = async () => { await _commandHandler.Handle(command, default); };

        //Act
        exception = await Should.ThrowAsync<AlreadyExistentMeasureUnitException>(action);

        //Assert
        exception.Message
            .ShouldBe($"Found Existent Measure Unit with same Name {existentMeasureUnit.Name} or same ShortName {existentMeasureUnit.ShortName}, Conflict Exception");

        await _dbContext
            .Received(0)
            .SaveChangesAsync(default);

        await _bus
            .Received(0)
            .PublishAsync(Arg.Any<MeasureUnitCreatedIntegrationEvent>());
    }
}