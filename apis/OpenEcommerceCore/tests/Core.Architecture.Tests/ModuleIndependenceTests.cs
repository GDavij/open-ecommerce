using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NetArchTest.Rules;
using Shouldly;
using Xunit;

namespace Core.Architecture.Tests;

public class ModuleIndependenceTests
{
    private static readonly Dictionary<string, Assembly> Modules = new()
    {
        ["Core.Modules.Stock"] = typeof(Core.Modules.Stock.DependencyInjection).Assembly,
        ["Core.Modules.UserAccess"] = typeof(Core.Modules.UserAccess.DependencyInjection).Assembly,
        ["Core.Modules.HumanResources"] = typeof(Core.Modules.HumanResources.DependencyInjection).Assembly,
        ["Core.Modules.Customers"] = typeof(Core.Modules.Customers.DependencyInjection).Assembly,
        ["Core.Modules.Ordering"] = typeof(Core.Modules.Ordering.DependencyInjection).Assembly,
        ["Core.Modules.Finance"] = typeof(Core.Modules.Finance.DependencyInjection).Assembly,
        ["Core.Modules.Audit"] = typeof(Core.Modules.Audit.DependencyInjection).Assembly,
        ["Core.Modules.Shipping"] = typeof(Core.Modules.Shipping.DependencyInjection).Assembly,
        ["Core.Modules.Invoicing"] = typeof(Core.Modules.Invoicing.DependencyInjection).Assembly
    };

    public static IEnumerable<object[]> ModulePairs()
    {
        foreach (var moduleName in Modules.Keys.OrderBy(name => name))
        {
            yield return new object[] { moduleName };
        }
    }

    [Theory]
    [MemberData(nameof(ModulePairs))]
    public void ConcreteModule_ShouldNotDependOn_AnyOtherConcreteModule(string moduleName)
    {
        var forbidden = Modules.Keys.Where(name => name != moduleName).ToArray();
        var result = Types.InAssembly(Modules[moduleName])
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"{moduleName} has illicit cross-module dependencies: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Fact]
    public void SharedModule_ShouldNotDependOn_AnyConcreteModule()
    {
        var result = Types.InAssembly(typeof(Core.Modules.Shared.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(Modules.Keys.Append("Core.API").ToArray())
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"Shared module has illicit module dependencies: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }
}
