using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Handlers;
using Core.Modules.Invoicing.Application.Queries;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Entities;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class TaxRateHandlersTests
{
    private readonly IInvoicingContext _context;

    public TaxRateHandlersTests()
    {
        _context = Substitute.For<IInvoicingContext>();
    }

    [Fact]
    public async Task SyncAnnualTaxRates_SeedsMissingStatesAndUpdatesExisting()
    {
        // Arrange: Existing SP rate in DB
        var existingSp = StateTaxRate.Create("SP", 17.5m, 12m, 0m, 1.65m, 7.6m, 2026);
        var rates = new List<StateTaxRate> { existingSp }.AsQueryable().BuildMockDbSet();
        _context.StateTaxRates.Returns(rates);

        var command = new SyncAnnualTaxRatesCommand(2026);

        // Act
        var result = await TaxRateHandler.Handle(command, _context, CancellationToken.None);

        // Assert
        result.ShouldNotBeEmpty();
        result.Count.ShouldBeGreaterThanOrEqualTo(11); // SP, RJ, MG, PR, RS, SC, BA, PE, CE, DF, GO

        // SP was updated from 17.5% to baseline 18.0%
        existingSp.StandardIcmsRate.ShouldBe(18.0m);

        await _context.StateTaxRates.Received().AddAsync(Arg.Is<StateTaxRate>(r => r.StateCode == "RJ"), Arg.Any<CancellationToken>());
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetStateTaxRates_ReturnsRatesFilteredByYear()
    {
        // Arrange
        var rate2026 = StateTaxRate.Create("SP", 18m, 12m, 0m, 1.65m, 7.6m, 2026);
        var rate2027 = StateTaxRate.Create("SP", 19m, 12m, 0m, 1.65m, 7.6m, 2027);
        var rates = new List<StateTaxRate> { rate2026, rate2027 }.AsQueryable().BuildMockDbSet();
        _context.StateTaxRates.Returns(rates);

        var query = new GetStateTaxRatesQuery(2026);

        // Act
        var result = await TaxRateHandler.Handle(query, _context, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Count.ShouldBe(1);
        result.First().EffectiveYear.ShouldBe(2026);
        result.First().StandardIcmsRate.ShouldBe(18m);
    }
}
