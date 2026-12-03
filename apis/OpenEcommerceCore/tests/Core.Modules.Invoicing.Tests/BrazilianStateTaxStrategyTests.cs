using Core.Modules.Invoicing.Application.Services;
using Core.Modules.Invoicing.Domain.Strategies;
using Shouldly;
using Xunit;

namespace Core.Modules.Invoicing.Tests;

public class BrazilianStateTaxStrategyTests
{
    [Fact]
    public void SaoPauloStrategy_InternalOperation_CalculatesCorrectTaxes()
    {
        // Arrange
        var strategy = new SaoPauloStateTaxStrategy();
        const decimal subtotal = 1000m;

        // Act
        strategy.CanHandle("SP", "SP").ShouldBeTrue();
        var result = strategy.CalculateTaxes("SP", "SP", subtotal);

        // Assert
        result.IcmsRate.ShouldBe(18.0m);
        result.IcmsAmount.ShouldBe(180.0m);
        result.PisRate.ShouldBe(1.65m);
        result.PisAmount.ShouldBe(16.5m);
        result.CofinsRate.ShouldBe(7.60m);
        result.CofinsAmount.ShouldBe(76.0m);
        result.DifalAmount.ShouldBe(0m);
        result.TotalTaxAmount.ShouldBe(272.5m);
    }

    [Fact]
    public void RioDeJaneiroStrategy_InterstateFromSp_CalculatesDifalAndFecp()
    {
        // Arrange
        var strategy = new RioDeJaneiroStateTaxStrategy();
        const decimal subtotal = 1000m;

        // Act
        strategy.CanHandle("SP", "RJ").ShouldBeTrue();
        var result = strategy.CalculateTaxes("SP", "RJ", subtotal);

        // Assert
        result.IcmsRate.ShouldBe(12.0m);
        result.IcmsAmount.ShouldBe(120.0m);
        result.DifalRate.ShouldBe(8.0m);
        result.DifalAmount.ShouldBe(80.0m);
        result.PisAmount.ShouldBe(16.5m);
        result.CofinsAmount.ShouldBe(76.0m);
        result.TotalTaxAmount.ShouldBe(292.5m);
    }

    [Fact]
    public void MinasGeraisStrategy_InterstateFromSp_CalculatesDifal()
    {
        // Arrange
        var strategy = new MinasGeraisStateTaxStrategy();
        const decimal subtotal = 1000m;

        // Act
        strategy.CanHandle("SP", "MG").ShouldBeTrue();
        var result = strategy.CalculateTaxes("SP", "MG", subtotal);

        // Assert
        result.IcmsRate.ShouldBe(12.0m);
        result.IcmsAmount.ShouldBe(120.0m);
        result.DifalRate.ShouldBe(6.0m);
        result.DifalAmount.ShouldBe(60.0m);
        result.TotalTaxAmount.ShouldBe(272.5m);
    }

    [Fact]
    public void BrazilianTaxCalculationService_RoutesCorrectStrategyAndComputesEffectiveRate()
    {
        // Arrange
        var strategies = new IBrazilianStateTaxStrategy[]
        {
            new SaoPauloStateTaxStrategy(),
            new RioDeJaneiroStateTaxStrategy(),
            new MinasGeraisStateTaxStrategy(),
            new ParanaStateTaxStrategy(),
            new RioGrandeDoSulStateTaxStrategy(),
            new DefaultBrazilianStateTaxStrategy()
        };

        var service = new BrazilianTaxCalculationService(strategies);

        // Act
        var spResult = service.Calculate("SP", "SP", 1000m);
        var rjResult = service.Calculate("SP", "RJ", 1000m);
        var baResult = service.Calculate("SP", "BA", 1000m); // Falls back to default strategy

        // Assert
        spResult.EffectiveTaxRate.ShouldBe(27.25m);
        rjResult.EffectiveTaxRate.ShouldBe(29.25m);
        baResult.IcmsRate.ShouldBe(7.0m); // Interstate rate to Northeast
        baResult.DifalRate.ShouldBe(10.0m); // 17% internal destination standard - 7% interstate = 10%
        baResult.TotalTaxAmount.ShouldBe(262.5m);
        baResult.EffectiveTaxRate.ShouldBe(26.25m);
    }
}
