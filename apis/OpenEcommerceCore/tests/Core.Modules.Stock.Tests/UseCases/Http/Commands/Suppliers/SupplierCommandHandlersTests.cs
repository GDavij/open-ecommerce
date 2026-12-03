using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Suppliers;
using Core.Modules.Stock.Application.Http.Commands.CreateSupplier;
using Core.Modules.Stock.Application.Http.Commands.DeleteSupplier;
using Core.Modules.Stock.Application.Http.Commands.UpdateSupplier;
using Core.Modules.Stock.Application.Http.Queries.GetSupplier;
using Core.Modules.Stock.Application.Http.Queries.SearchSuppliers;
using Core.Modules.Stock.Domain.Constants;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.CreateSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.DeleteSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.UpdateSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.GetSupplier;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchSuppliers;
using Core.Modules.Stock.Domain.Entities;
using Core.Modules.Stock.Domain.Exceptions.Supplier;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Wolverine;
using Xunit;

namespace Core.Modules.Stock.Tests.UseCases.Http.Commands.Suppliers;

public class SupplierCommandHandlersTests
{
    private readonly IStockContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IAppConfigService _configService;

    public SupplierCommandHandlersTests()
    {
        _dbContext = Substitute.For<IStockContext>();
        _bus = Substitute.For<IMessageBus>();
        _configService = Substitute.For<IAppConfigService>();
        _configService.GetEnvironmentVariable(StockModuleUrls.AdministrativeDashboardEnvironmentVariable)
            .Returns("http://localhost:3000");
    }

    [Fact]
    public async Task CreateSupplier_ShouldPersistAndPublishEvent_WhenValid()
    {
        // Arrange
        var suppliers = new List<Supplier>().BuildMockDbSet();
        _dbContext.Suppliers.Returns(suppliers);

        var handler = new CreateSupplierCommandHandler(_dbContext, _bus, _configService);
        var command = new CreateSupplierCommand
        {
            Name = "Global Logistics Ltd",
            Email = "contact@globallogistics.com",
            Phone = "+123456789",
            State = "CA",
            ZipCode = 90210,
            Neighbourhood = "Beverly",
            Street = "Rodeo Dr"
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldNotBe(Guid.Empty);
        result.Resource.ShouldContain(result.Id.ToString());

        _dbContext.Suppliers.Received(1).Add(Arg.Is<Supplier>(s => s.Name == "Global Logistics Ltd"));
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Is<SupplierCreatedIntegrationEvent>(e => e.Name == "Global Logistics Ltd"));
    }

    [Fact]
    public async Task CreateSupplier_ShouldThrowConflict_WhenSupplierAlreadyExists()
    {
        // Arrange
        var existing = Supplier.Create(
            Guid.NewGuid(),
            "Global Logistics Ltd",
            "contact@globallogistics.com",
            "+123456789",
            Address.Create("CA", 90210, "Beverly", "Rodeo Dr"));

        var suppliers = new List<Supplier> { existing }.BuildMockDbSet();
        _dbContext.Suppliers.Returns(suppliers);

        var handler = new CreateSupplierCommandHandler(_dbContext, _bus, _configService);
        var command = new CreateSupplierCommand
        {
            Name = "Global Logistics Ltd",
            Email = "contact@globallogistics.com"
        };

        // Act & Assert
        await Should.ThrowAsync<AlreadyExistentSupplierException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateSupplier_ShouldUpdateAndPublishEvent_WhenValid()
    {
        // Arrange
        var id = Guid.NewGuid();
        var existing = Supplier.Create(
            id,
            "Old Name",
            "old@example.com",
            "+111111",
            Address.Create("NY", 10001, "Manhattan", "5th Ave"));

        var suppliers = new List<Supplier> { existing }.BuildMockDbSet();
        _dbContext.Suppliers.Returns(suppliers);

        var handler = new UpdateSupplierCommandHandler(_dbContext, _bus, _configService);
        var command = new UpdateSupplierCommand
        {
            Id = id,
            Name = "New Name",
            Email = "new@example.com",
            Phone = "+222222",
            State = "CA",
            ZipCode = 90210,
            Neighbourhood = "Beverly",
            Street = "Wilshire Blvd"
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        existing.Name.ShouldBe("New Name");
        existing.Email.ShouldBe("new@example.com");
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Is<SupplierUpdatedIntegrationEvent>(e => e.Name == "New Name"));
    }

    [Fact]
    public async Task DeleteSupplier_ShouldRemoveAndPublishEvent_WhenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var address = Address.Create("CA", 90210, "Beverly", "Rodeo Dr");
        var existing = Supplier.Create(id, "To Delete", "delete@example.com", "+123", address);

        var suppliers = new List<Supplier> { existing }.BuildMockDbSet();
        _dbContext.Suppliers.Returns(suppliers);

        var handler = new DeleteSupplierCommandHandler(_dbContext, _bus);
        var command = new DeleteSupplierCommand(id);

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        _dbContext.Suppliers.Received(1).Remove(existing);
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _bus.Received(1).PublishAsync(Arg.Is<SupplierDeletedIntegrationEvent>(e => e.Id == id));
    }

    [Fact]
    public async Task GetSupplier_ShouldReturnSupplierDetails_WhenFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        var address = Address.Create("CA", 90210, "Beverly", "Rodeo Dr");
        var existing = Supplier.Create(id, "Acme Supplier", "acme@example.com", "+123", address);

        var suppliers = new List<Supplier> { existing }.BuildMockDbSet();
        _dbContext.Suppliers.Returns(suppliers);

        var handler = new GetSupplierQueryHandler(_dbContext);
        var query = new GetSupplierQuery(id);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe(id);
        result.Name.ShouldBe("Acme Supplier");
        result.State.ShouldBe("CA");
    }

    [Fact]
    public async Task SearchSuppliers_ShouldReturnPaginatedList()
    {
        // Arrange
        var address = Address.Create("CA", 90210, "Beverly", "Rodeo Dr");
        var list = new List<Supplier>
        {
            Supplier.Create(Guid.NewGuid(), "Alpha Supplier", "alpha@example.com", "+111", address),
            Supplier.Create(Guid.NewGuid(), "Beta Supplier", "beta@example.com", "+222", address)
        }.BuildMockDbSet();

        _dbContext.Suppliers.Returns(list);

        var handler = new SearchSuppliersQueryHandler(_dbContext);
        var query = new SearchSuppliersQuery(Page: 1, SearchTerm: "Alpha");

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Page.Count.ShouldBe(1);
        result.Page[0].Name.ShouldBe("Alpha Supplier");
    }
}
